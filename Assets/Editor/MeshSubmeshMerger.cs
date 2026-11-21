using System;
using System.Collections.Generic;
using Unity.Collections;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace SwarmLab.EditorTools
{
    public static class MeshSubmeshMerger
    {
        private const string MenuPath = "Tools/SwarmLab/Merge Selected Mesh Submeshes";
        private const string SourceFolder = "Assets/Generated/LODs";
        private const string OutputFolder = SourceFolder + "/Merged";

        [MenuItem(MenuPath)]
        private static void MergeSelectedMesh()
        {
            Mesh sourceMesh = Selection.activeObject as Mesh;

            if (sourceMesh == null)
            {
                Debug.LogError("Select an extracted Mesh asset (LOD0, LOD2, or LOD4).");
                return;
            }

            string sourcePath = AssetDatabase.GetAssetPath(sourceMesh);

            if (!sourcePath.StartsWith(SourceFolder + "/", StringComparison.Ordinal) ||
                sourcePath.StartsWith(OutputFolder + "/", StringComparison.Ordinal) ||
                !sourcePath.EndsWith(".asset", StringComparison.OrdinalIgnoreCase))
            {
                Debug.LogError(
                    $"Select a source .asset in '{SourceFolder}', not a merged result or FBX.");
                return;
            }

            if (sourceMesh.lodCount != 1)
            {
                Debug.LogError("Extract one internal Mesh LOD before merging its submeshes.");
                return;
            }

            if (sourceMesh.subMeshCount == 0 || sourceMesh.vertexCount == 0)
            {
                Debug.LogError("The selected Mesh has no renderable geometry.");
                return;
            }

            // Skinning and blend shapes have vertex-indexed data outside the regular
            // vertex streams. This utility deliberately rejects them instead of
            // silently producing an invalid animated Mesh.
            if (sourceMesh.blendShapeCount > 0 ||
                sourceMesh.bindposeCount > 0 ||
                sourceMesh.HasVertexAttribute(VertexAttribute.BlendWeight) ||
                sourceMesh.HasVertexAttribute(VertexAttribute.BlendIndices))
            {
                Debug.LogError("Skinned meshes and blend shapes are not supported.");
                return;
            }

            if (!AssetDatabase.IsValidFolder(OutputFolder))
            {
                AssetDatabase.CreateFolder(SourceFolder, "Merged");
            }

            string outputPath = $"{OutputFolder}/{sourceMesh.name}_Merged.asset";
            UnityEngine.Object currentAsset = AssetDatabase.LoadMainAssetAtPath(outputPath);
            Mesh existingMesh = currentAsset as Mesh;

            if (currentAsset != null && existingMesh == null)
            {
                Debug.LogError($"The output path is occupied by a non-Mesh asset: {outputPath}");
                return;
            }

            if (existingMesh != null &&
                !EditorUtility.DisplayDialog(
                    "Regenerate merged Mesh?",
                    $"This will update '{outputPath}' in place and preserve its GUID " +
                    "and prefab references. The source Mesh will not change.",
                    "Regenerate",
                    "Cancel"))
            {
                return;
            }

            Mesh generatedMesh = null;

            try
            {
                int[] triangles = CollectTriangles(sourceMesh);
                int[] oldToNew = new int[sourceMesh.vertexCount];

                for (int i = 0; i < oldToNew.Length; i++)
                {
                    oldToNew[i] = -1;
                }

                List<int> originalVertexIndices = new List<int>();
                int[] remappedTriangles = new int[triangles.Length];

                for (int i = 0; i < triangles.Length; i++)
                {
                    int oldIndex = triangles[i];

                    if (oldIndex < 0 || oldIndex >= sourceMesh.vertexCount)
                    {
                        throw new InvalidOperationException(
                            $"Triangle index {oldIndex} is outside the source vertex buffer.");
                    }

                    int newIndex = oldToNew[oldIndex];

                    if (newIndex == -1)
                    {
                        newIndex = originalVertexIndices.Count;
                        oldToNew[oldIndex] = newIndex;
                        originalVertexIndices.Add(oldIndex);
                    }

                    remappedTriangles[i] = newIndex;
                }

                generatedMesh = BuildCompactMesh(
                    sourceMesh,
                    originalVertexIndices,
                    remappedTriangles);

                if (generatedMesh.vertexCount != originalVertexIndices.Count ||
                    generatedMesh.subMeshCount != 1 ||
                    generatedMesh.GetIndexCount(0) != (uint)triangles.Length)
                {
                    throw new InvalidOperationException("Output Mesh validation failed.");
                }

                Mesh outputMesh;

                if (existingMesh == null)
                {
                    AssetDatabase.CreateAsset(generatedMesh, outputPath);
                    outputMesh = generatedMesh;
                    generatedMesh = null;
                }
                else
                {
                    // Update the existing asset in place, preserving its GUID.
                    EditorUtility.CopySerialized(generatedMesh, existingMesh);
                    EditorUtility.SetDirty(existingMesh);
                    outputMesh = existingMesh;
                }

                // These meshes are render-only; release the CPU-side copy.
                outputMesh.UploadMeshData(true);
                EditorUtility.SetDirty(outputMesh);
                AssetDatabase.SaveAssets();

                Selection.activeObject = outputMesh;
                EditorGUIUtility.PingObject(outputMesh);

                Debug.Log(
                    $"Merged and compacted '{sourceMesh.name}': " +
                    $"vertices {sourceMesh.vertexCount} -> {outputMesh.vertexCount}, " +
                    $"triangles {triangles.Length / 3}, " +
                    $"submeshes {sourceMesh.subMeshCount} -> 1. " +
                    $"Saved: {outputPath}");
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
            }
            finally
            {
                if (generatedMesh != null)
                {
                    UnityEngine.Object.DestroyImmediate(generatedMesh);
                }
            }
        }

        private static int[] CollectTriangles(Mesh sourceMesh)
        {
            List<int> indices = new List<int>();

            for (int subMeshIndex = 0; subMeshIndex < sourceMesh.subMeshCount; subMeshIndex++)
            {
                if (sourceMesh.GetTopology(subMeshIndex) != MeshTopology.Triangles)
                {
                    throw new NotSupportedException(
                        $"Submesh {subMeshIndex} has non-triangle topology.");
                }

                // 'true' applies each source submesh's baseVertex offset.
                indices.AddRange(sourceMesh.GetTriangles(subMeshIndex, true));
            }

            if (indices.Count == 0 || indices.Count % 3 != 0)
            {
                throw new InvalidOperationException("Invalid or empty triangle index buffer.");
            }

            return indices.ToArray();
        }

        private static Mesh BuildCompactMesh(
            Mesh sourceMesh,
            List<int> originalVertexIndices,
            int[] remappedTriangles)
        {
            int vertexCount = originalVertexIndices.Count;
            IndexFormat indexFormat = vertexCount <= ushort.MaxValue
                ? IndexFormat.UInt16
                : IndexFormat.UInt32;

            Mesh compactMesh = new Mesh
            {
                name = sourceMesh.name + "_Merged",
                indexFormat = indexFormat
            };

            Mesh.MeshDataArray destinationDataArray = Mesh.AllocateWritableMeshData(1);
            bool destinationDisposedByApply = false;

            try
            {
                using (Mesh.MeshDataArray sourceDataArray =
                    MeshUtility.AcquireReadOnlyMeshData(sourceMesh))
                {
                    Mesh.MeshData sourceData = sourceDataArray[0];
                    Mesh.MeshData destinationData = destinationDataArray[0];

                    destinationData.SetVertexBufferParams(
                        vertexCount,
                        sourceMesh.GetVertexAttributes());

                    destinationData.SetIndexBufferParams(
                        remappedTriangles.Length,
                        indexFormat);

                    if (destinationData.vertexBufferCount != sourceData.vertexBufferCount)
                    {
                        throw new InvalidOperationException("Vertex stream layout mismatch.");
                    }

                    for (int stream = 0; stream < sourceData.vertexBufferCount; stream++)
                    {
                        int sourceStride = sourceData.GetVertexBufferStride(stream);
                        int destinationStride = destinationData.GetVertexBufferStride(stream);

                        if (sourceStride != destinationStride)
                        {
                            throw new InvalidOperationException("Vertex stride mismatch.");
                        }

                        NativeArray<byte> sourceBytes = sourceData.GetVertexData<byte>(stream);
                        NativeArray<byte> destinationBytes = destinationData.GetVertexData<byte>(stream);

                        for (int newIndex = 0; newIndex < vertexCount; newIndex++)
                        {
                            int sourceOffset = originalVertexIndices[newIndex] * sourceStride;
                            int destinationOffset = newIndex * destinationStride;

                            for (int byteIndex = 0; byteIndex < sourceStride; byteIndex++)
                            {
                                destinationBytes[destinationOffset + byteIndex] =
                                    sourceBytes[sourceOffset + byteIndex];
                            }
                        }
                    }

                    if (indexFormat == IndexFormat.UInt16)
                    {
                        NativeArray<ushort> indexData = destinationData.GetIndexData<ushort>();

                        for (int i = 0; i < remappedTriangles.Length; i++)
                        {
                            indexData[i] = (ushort)remappedTriangles[i];
                        }
                    }
                    else
                    {
                        NativeArray<uint> indexData = destinationData.GetIndexData<uint>();

                        for (int i = 0; i < remappedTriangles.Length; i++)
                        {
                            indexData[i] = (uint)remappedTriangles[i];
                        }
                    }

                    destinationData.subMeshCount = 1;

                    SubMeshDescriptor descriptor = new SubMeshDescriptor(
                        0,
                        remappedTriangles.Length,
                        MeshTopology.Triangles)
                    {
                        bounds = sourceMesh.bounds,
                        firstVertex = 0,
                        vertexCount = vertexCount
                    };

                    destinationData.SetSubMesh(
                        0,
                        descriptor,
                        MeshUpdateFlags.DontRecalculateBounds);

                    Mesh.ApplyAndDisposeWritableMeshData(
                        destinationDataArray,
                        compactMesh,
                        MeshUpdateFlags.DontRecalculateBounds);

                    destinationDisposedByApply = true;
                }

                // Conservative bounds are safe for all extracted LODs.
                compactMesh.bounds = sourceMesh.bounds;
                return compactMesh;
            }
            catch
            {
                UnityEngine.Object.DestroyImmediate(compactMesh);
                throw;
            }
            finally
            {
                if (!destinationDisposedByApply)
                {
                    destinationDataArray.Dispose();
                }
            }
        }

        [MenuItem(MenuPath, true)]
        private static bool CanMergeSelectedMesh()
        {
            return Selection.activeObject is Mesh;
        }
    }
}
