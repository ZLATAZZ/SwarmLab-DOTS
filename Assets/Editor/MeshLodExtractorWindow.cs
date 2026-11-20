using UnityEditor;
using UnityEngine;

namespace SwarmLab.EditorTools
{
    public sealed class MeshLodExtractorWindow : EditorWindow
    {
        private const string DefaultOutputFolder = "Assets/Generated/LODs";

        private Mesh _sourceMesh;

        [MenuItem("Tools/SwarmLab/Mesh LOD Extractor")]
        private static void Open()
        {
            GetWindow<MeshLodExtractorWindow>("Mesh LOD Extractor");
        }

        private void OnGUI()
        {
            EditorGUILayout.LabelField(
                "Mesh LOD Extractor",
                EditorStyles.boldLabel);

            EditorGUILayout.Space();

            EditorGUILayout.HelpBox(
                "Extracts Unity-generated Mesh LOD levels into standalone Mesh assets. " +
                "The source mesh is not modified.",
                MessageType.Info);

            EditorGUILayout.Space();

            _sourceMesh = (Mesh)EditorGUILayout.ObjectField(
                "Source Mesh",
                _sourceMesh,
                typeof(Mesh),
                false);

            EditorGUILayout.Space();

            if (_sourceMesh == null)
            {
                EditorGUILayout.HelpBox(
                    "Select a Mesh asset that already contains generated Mesh LODs.",
                    MessageType.Warning);

                return;
            }

            DrawMeshInformation();

            EditorGUILayout.Space();

            EditorGUILayout.LabelField(
                "Output",
                DefaultOutputFolder);

            EditorGUILayout.Space();

            using (new EditorGUI.DisabledScope(_sourceMesh.lodCount <= 1))
            {
                if (GUILayout.Button("Extract All LODs"))
                {
                    ExtractAllLods();
                }
            }

            if (_sourceMesh.lodCount <= 1)
            {
                EditorGUILayout.HelpBox(
                    "This mesh contains only LOD0. Enable Generate Mesh LODs " +
                    "on the model importer and click Apply first.",
                    MessageType.Error);
            }
        }

        private void DrawMeshInformation()
        {
            EditorGUILayout.LabelField(
                "Mesh",
                _sourceMesh.name);

            EditorGUILayout.LabelField(
                "LOD Count",
                _sourceMesh.lodCount.ToString());

            EditorGUILayout.LabelField(
                "Submesh Count",
                _sourceMesh.subMeshCount.ToString());

            EditorGUILayout.LabelField(
                "Vertex Count",
                _sourceMesh.vertexCount.ToString());

            EditorGUILayout.Space();

            EditorGUILayout.LabelField(
                "Generated LODs",
                EditorStyles.boldLabel);

            for (int lodLevel = 0; lodLevel < _sourceMesh.lodCount; lodLevel++)
            {
                long indexCount = GetLodIndexCount(_sourceMesh, lodLevel);
                long triangleCount = indexCount / 3;

                EditorGUILayout.LabelField(
                    $"LOD {lodLevel}",
                    $"{triangleCount:N0} triangles");
            }
        }

        private void ExtractAllLods()
        {
            EnsureAssetFolderExists(DefaultOutputFolder);

            for (int lodLevel = 0; lodLevel < _sourceMesh.lodCount; lodLevel++)
            {
                Mesh extractedMesh = CreateStandaloneLodMesh(
                    _sourceMesh,
                    lodLevel);

                string assetName =
                    $"{_sourceMesh.name}_LOD{lodLevel}.asset";

                string assetPath =
                    $"{DefaultOutputFolder}/{assetName}";

                SaveOrUpdateMeshAsset(
                    extractedMesh,
                    assetPath);
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            DefaultAsset outputFolder =
                AssetDatabase.LoadAssetAtPath<DefaultAsset>(
                    DefaultOutputFolder);

            if (outputFolder != null)
            {
                Selection.activeObject = outputFolder;
                EditorGUIUtility.PingObject(outputFolder);
            }

            UnityEngine.Debug.Log(
                $"Extracted {_sourceMesh.lodCount} LOD meshes " +
                $"from '{_sourceMesh.name}' to '{DefaultOutputFolder}'.");

            EditorUtility.DisplayDialog(
                "Mesh LOD Extractor",
                $"Successfully extracted {_sourceMesh.lodCount} LOD levels.",
                "OK");
        }

        private static Mesh CreateStandaloneLodMesh(
            Mesh sourceMesh,
            int lodLevel)
        {
            Mesh extractedMesh =
                UnityEngine.Object.Instantiate(sourceMesh);

            extractedMesh.name =
                $"{sourceMesh.name}_LOD{lodLevel}";

            extractedMesh.hideFlags = HideFlags.None;

            // The extracted asset represents only one concrete LOD.
            extractedMesh.lodCount = 1;

            for (
                int subMeshIndex = 0;
                subMeshIndex < sourceMesh.subMeshCount;
                subMeshIndex++)
            {
                int[] indices = sourceMesh.GetIndices(
                    subMeshIndex,
                    lodLevel,
                    true);

                MeshTopology topology =
                    sourceMesh.GetTopology(subMeshIndex);

                extractedMesh.SetIndices(
                    indices,
                    topology,
                    subMeshIndex,
                    false,
                    0);
            }

            extractedMesh.RecalculateBounds();

            return extractedMesh;
        }

        private static long GetLodIndexCount(
            Mesh mesh,
            int lodLevel)
        {
            long totalIndexCount = 0;

            for (
                int subMeshIndex = 0;
                subMeshIndex < mesh.subMeshCount;
                subMeshIndex++)
            {
                totalIndexCount += mesh.GetIndexCount(
                    subMeshIndex,
                    lodLevel);
            }

            return totalIndexCount;
        }

        private static void SaveOrUpdateMeshAsset(
            Mesh mesh,
            string assetPath)
        {
            Mesh existingMesh =
                AssetDatabase.LoadAssetAtPath<Mesh>(assetPath);

            if (existingMesh == null)
            {
                AssetDatabase.CreateAsset(
                    mesh,
                    assetPath);

                return;
            }

            EditorUtility.CopySerialized(
                mesh,
                existingMesh);

            EditorUtility.SetDirty(existingMesh);

            UnityEngine.Object.DestroyImmediate(mesh);
        }

        private static void EnsureAssetFolderExists(
            string folderPath)
        {
            if (AssetDatabase.IsValidFolder(folderPath))
            {
                return;
            }

            string[] folders = folderPath.Split('/');

            string currentPath = folders[0];

            for (int i = 1; i < folders.Length; i++)
            {
                string nextPath =
                    $"{currentPath}/{folders[i]}";

                if (!AssetDatabase.IsValidFolder(nextPath))
                {
                    AssetDatabase.CreateFolder(
                        currentPath,
                        folders[i]);
                }

                currentPath = nextPath;
            }
        }
    }
}