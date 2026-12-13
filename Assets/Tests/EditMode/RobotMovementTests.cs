using Unity.Core;
using NUnit.Framework;
using Unity.Entities;
using SwarmLab.Simulation.Components;
using SwarmLab.Simulation.Systems;
using Unity.Mathematics;
using Unity.Transforms;

namespace SwarmLab.Tests.EditMode
{
    public sealed class RobotMovementTests
    {
        private World _world;
        private const float DefaultSpeed = 5f;
        private const float DefaultSteeringStrength = 10f;

        [SetUp]
        public void SetUp()
        {
            _world = new World("Robot Movement Tests");
        }

        [Test]
        public void RobotMovement_ArrivedRobotStops()
        {
            float3 targetPosition = new float3(2f, 0f, 0f);
            float3 initialPosition = new float3(2.005f, 0f, 0f);
            float3 initialVelocity = new float3(5f, 0f, 0f);

            Entity robot = CreateRobot(initialPosition, targetPosition, initialVelocity);

            float deltaTime = 1f/60f;

            _world.SetTime(new TimeData(deltaTime, deltaTime));

            SystemHandle robotMovementSystem = _world.GetOrCreateSystem<RobotMovementSystem>();
            robotMovementSystem.Update(_world.Unmanaged);

            _world.EntityManager.CompleteDependencyBeforeRO<RobotVelocity>();

            RobotVelocity robotVelocity = _world.EntityManager.GetComponentData<RobotVelocity>(robot);
            LocalTransform localTransform = _world.EntityManager.GetComponentData<LocalTransform>(robot);

            Assert.That(robotVelocity.Value, Is.EqualTo(float3.zero), "Robot should stop moving when it has arrived at the target.");
            Assert.That(localTransform.Position, Is.EqualTo(targetPosition), "Robot should be at the target position after movement.");
        }

        private Entity CreateRobot(float3 position, float3 targetPosition, float3 velocity)
        {
            EntityManager entityManager = _world.EntityManager;
            Entity robot = entityManager.CreateEntity(
                typeof(LocalTransform),
                typeof(RobotTarget),
                typeof(RobotVelocity),
                typeof(RobotMovement));
            entityManager.SetComponentData(robot, new RobotVelocity
            {
                Value = velocity
            });
            entityManager.SetComponentData(robot, LocalTransform.FromPosition(position));
            entityManager.SetComponentData(robot, new RobotTarget
            {
                Position = targetPosition
            });
            entityManager.SetComponentData(robot, new RobotMovement
            {
                Speed = DefaultSpeed,
                SteeringStrength = DefaultSteeringStrength
            });
            return robot;
        }

        [TearDown]
        public void TearDown()
        {
            _world?.Dispose();
        }
    }
}
