using NUnit.Framework;
using Unity.Entities;
using SwarmLab.Formations.Components;
using SwarmLab.Formations.Systems;
using Unity.Mathematics;
using SwarmLab.Simulation.Components;
using System.Collections.Generic;

namespace SwarmLab.Tests.EditMode
{
    public sealed class RingFormationTests
    {
        private World _world;
        private const int RobotCount = 16;
        private const float Radius = 1f;
        private const float Spacing = 0.5f;
        private const float RadiusTolerance = 0.0001f;
        private const float AngleTolerance = 0.001f;

        [SetUp]
        public void SetUp()
        {
            _world = new World("Ring Formation Tests");
            _world.GetOrCreateSystemManaged<EndSimulationEntityCommandBufferSystem>();
        }

        [Test]
        public void RingFormation_GenerateValidTargets()
        {
            Entity[] robots = CreateRobots();

            float3 center = float3.zero;

            CreateFormationRequest(center);


            SystemHandle ringFormationSystem = _world.GetOrCreateSystem<RingFormationSystem>();

            ringFormationSystem.Update(_world.Unmanaged);

            _world.EntityManager.CompleteDependencyBeforeRO<RobotTarget>();

            EndSimulationEntityCommandBufferSystem ecbSystem = _world.GetExistingSystemManaged<EndSimulationEntityCommandBufferSystem>();

            ecbSystem.Update();


            EntityManager entityManager = _world.EntityManager;

            List<float> firstRingAngles = new List<float>();

            List<float> secondRingAngles = new List<float>();

            for (int i = 0; i < robots.Length; i++)
            {
                RobotTarget target = entityManager.GetComponentData<RobotTarget>(robots[i]);

                Assert.That(math.all(math.isfinite(target.Position)), Is.True, $"Robot {i} has invalid target coordinates.");

                float actualRadius = math.distance(center.xy, target.Position.xy);


                bool onFirstRing = math.abs(actualRadius - Radius) <= RadiusTolerance;

                bool onSecondRing = math.abs(actualRadius - (Radius + Spacing)) <= RadiusTolerance;

                Assert.That(onFirstRing || onSecondRing, Is.True, $"Robot {i} is not positioned on a valid ring.");

                Assert.That(target.Position.z, Is.EqualTo(center.z), $"Robot {i} has an invalid Z coordinate.");

                float angle = math.atan2(target.Position.y - center.y, target.Position.x - center.x);

                if (onFirstRing)
                {
                    firstRingAngles.Add(angle);
                }
                else if (onSecondRing)
                {
                    secondRingAngles.Add(angle);
                } 
            }

            firstRingAngles.Sort();
            secondRingAngles.Sort();

            AssertUniformAngularSpacing(firstRingAngles);
            AssertUniformAngularSpacing(secondRingAngles);
        }

        private Entity[] CreateRobots()
        {
            EntityManager entityManager = _world.EntityManager;

            Entity[] robots = new Entity[RobotCount];

            for (int i = 0; i < RobotCount; i++)
            {
                Entity robot = entityManager.CreateEntity(
                    typeof(RobotTarget),
                    typeof(RobotIndex),
                    typeof(RobotTag));

                entityManager.SetComponentData(robot, new RobotIndex
                {
                    Value = i
                });

                robots[i] = robot;
            }

            return robots;
        }

        private void CreateFormationRequest(float3 center)
        {
            EntityManager entityManager = _world.EntityManager;

            Entity request = entityManager.CreateEntity(
                typeof(RingSettings),
                typeof(RingFormationRequest),
                typeof(FormationOrigin));

            entityManager.SetComponentData(request, new RingSettings
            {
                Radius = Radius,
                Spacing = Spacing
            });

            entityManager.SetComponentData(request, new FormationOrigin
            {
                Position = center
            });
        }

        private void AssertUniformAngularSpacing(List<float> angles)
        {
            Assert.That(angles.Count, Is.GreaterThanOrEqualTo(2));

            int anglesAmount = angles.Count;
            float expectedSpacing = 2 * math.PI / anglesAmount;

            for (int i = 0; i < anglesAmount; i++)
            {
                float nextAngle = i == anglesAmount - 1? angles[0] + 2f * math.PI : angles[i + 1];

                float actualSpacing = nextAngle - angles[i];

                Assert.That(actualSpacing, Is.EqualTo(expectedSpacing).Within(AngleTolerance), $"Angular spacing between robot {i} and robot {(i + 1) % anglesAmount} is not uniform.");
            }
        }

        [TearDown]
        public void TearDown()
        {
            _world?.Dispose();
        }
    }
}