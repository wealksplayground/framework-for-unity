using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using WealksPlayground.Components.CharacterControllers.Runtime.Kinematic;
using Object = UnityEngine.Object;

namespace WealksPlayground.Components.CharacterControllers.Tests {
    // Unity does not update the characters outside Play mode, so the tests move them frame by frame. They use the default
    // values of the controller: it walks at 3 m/s, climbs steps of 0.35 m and slopes of 55 degrees, and crouches to 0.95 m.
    public class KinematicControllerTests {
        private const float DELTA_TIME = 1f / 60f;
        private const float RADIUS = 0.35f;
        private const float STANDING_HEIGHT = 1.9f;
        private const float CROUCHED_HEIGHT = 0.95f;
        private const float TOLERANCE = 0.05f;
        private const float TAP_TIME = 0.05f;
        private const float HOLD_TIME = 0.35f;

        // Private variables
        private readonly List<GameObject> level = new List<GameObject>();
        private TestCharacter character;

        [SetUp]
        public void SetUp() {
            CreateBlock(Vector3.down * 0.5f, new Vector3(60f, 1f, 60f));
        }

        [TearDown]
        public void TearDown() {
            Object.DestroyImmediate(character.gameObject);
            foreach (var block in level)
                Object.DestroyImmediate(block);
            level.Clear();
        }

        #region Ground
        [Test]
        public void Tick_OnTheFloor_StaysOnIt() {
            CreateCharacter(Vector3.zero);

            Move(1f);

            Assert.That(character.IsGrounded, Is.True);
            Assert.That(character.transform.position.y, Is.EqualTo(0f).Within(TOLERANCE));
        }

        [Test]
        public void Tick_InTheAir_FallsToTheFloor() {
            CreateCharacter(Vector3.up * 3f);
            var wasGrounded = character.IsGrounded;

            Move(1.5f);

            Assert.That(wasGrounded, Is.False);
            Assert.That(character.IsGrounded, Is.True);
            Assert.That(character.transform.position.y, Is.EqualTo(0f).Within(TOLERANCE));
        }

        [Test]
        public void SetMovementDirection_Forward_WalksAtTheMaximumSpeed() {
            CreateCharacter(Vector3.zero);
            character.Direction = Vector3.forward;
            Move(1f);
            var start = character.transform.position.z;

            Move(1f);

            Assert.That(character.transform.position.z - start, Is.EqualTo(3f).Within(TOLERANCE));
        }

        [Test]
        public void SetMovementSpeed_BeforeTheFirstFrame_ReplacesTheDefaultSpeed() {
            CreateCharacter(Vector3.zero, 1.5f);
            character.Direction = Vector3.forward;
            Move(1f);
            var start = character.transform.position.z;

            Move(1f);

            Assert.That(character.transform.position.z - start, Is.EqualTo(1.5f).Within(TOLERANCE));
        }
        #endregion

        #region Jump
        [Test]
        public void SetJump_HeldLonger_JumpsHigher() {
            CreateCharacter(Vector3.zero);

            var tapHeight = Jump(TAP_TIME);
            var holdHeight = Jump(HOLD_TIME);

            Assert.That(tapHeight, Is.InRange(0.6f, 0.9f));
            Assert.That(holdHeight, Is.EqualTo(1.75f).Within(0.1f));
            Assert.That(character.Jumps, Is.EqualTo(2));
            Assert.That(character.IsGrounded, Is.True);
        }

        [Test]
        public void SetJump_Falling_DoesNotJump() {
            CreateCharacter(Vector3.up * 5f);

            character.IsJumpHeld = true;
            Move(TAP_TIME);

            Assert.That(character.IsGrounded, Is.False);
            Assert.That(character.Jumps, Is.EqualTo(0));
        }

        [Test]
        public void SetJump_DuringAJump_DoesNotJumpAgain() {
            CreateCharacter(Vector3.zero);
            character.IsJumpHeld = true;
            Move(TAP_TIME);
            character.IsJumpHeld = false;
            Move(0.1f);

            character.IsJumpHeld = true;
            Move(TAP_TIME);

            Assert.That(character.Jumps, Is.EqualTo(1));
        }

        [Test]
        public void SetJump_PressedRightBeforeLanding_JumpsWhenItLands() {
            CreateCharacter(Vector3.zero);
            character.IsJumpHeld = true;
            Move(TAP_TIME);
            character.IsJumpHeld = false;
            Move(0.45f);
            var pressHeight = character.transform.position.y;

            character.IsJumpHeld = true;
            var top = Move(0.7f);

            Assert.That(pressHeight, Is.InRange(0.2f, 0.6f));
            Assert.That(character.Jumps, Is.EqualTo(2));
            Assert.That(top, Is.EqualTo(1.75f).Within(0.1f));
        }

        [Test]
        public void SetJump_UnderACeiling_FallsBack() {
            CreateCeiling(2.4f);
            CreateCharacter(Vector3.zero);

            var height = Jump(HOLD_TIME);

            Assert.That(height, Is.EqualTo(0.5f).Within(TOLERANCE));
            Assert.That(character.IsGrounded, Is.True);
        }

        [Test]
        public void SetJump_HeldWithTheHeadAgainstACeiling_DoesNotRepeatTheJump() {
            CreateCeiling(STANDING_HEIGHT + 0.03f);
            CreateCharacter(Vector3.zero);

            character.IsJumpHeld = true;
            Move(1f);

            Assert.That(character.Jumps, Is.LessThanOrEqualTo(1));
        }
        #endregion

        #region Steps and slopes
        [TestCase(0.1f, 3f, 0f, true)]
        [TestCase(0.35f, 3f, 0f, true)]
        [TestCase(0.35f, 0.75f, 0f, true)]
        [TestCase(0.35f, 6f, 0f, true)]
        [TestCase(0.35f, 3f, 45f, true)]
        [TestCase(0.35f, 3f, 75f, true)]
        [TestCase(0.2f, 1.5f, 75f, true)]
        [TestCase(0.5f, 3f, 0f, false)]
        [TestCase(0.5f, 6f, 45f, false)]
        public void SetMovementDirection_AgainstAStep_ClimbsItUpToTheStepHeight(float height, float speed, float angle, bool isClimbed) {
            CreateBlock(new Vector3(0f, height / 2f, 16f), new Vector3(40f, height, 30f));
            CreateCharacter(Vector3.zero, speed);
            character.Direction = Quaternion.Euler(0f, angle, 0f) * Vector3.forward;

            Move(3.5f);

            Assert.That(character.transform.position.y, Is.EqualTo(isClimbed ? height : 0f).Within(TOLERANCE));
        }

        // The jump has to start in the frame in which the character reaches the step, so there is a start for each centimetre
        // of that frame. A box has no rounded bottom, so it cannot slide over the edge of the wall either.
        [Test]
        public void SetJump_AgainstAStep_DoesNotClimbTheWallBehindIt([Values(0f, 0.01f, 0.02f, 0.03f, 0.04f)] float start) {
            CreateBlock(new Vector3(0f, 0.1f, 1.15f), new Vector3(10f, 0.2f, 0.3f));
            CreateBlock(new Vector3(0f, 1.15f, 5f), new Vector3(10f, 2.3f, 5f));
            CreateCharacter(Vector3.forward * start, isBox: true);
            character.Direction = Vector3.forward;
            while (character.transform.position.z < 0.55f)
                Move(DELTA_TIME);

            var height = Jump(HOLD_TIME);

            Assert.That(height, Is.InRange(1.6f, 2.1f));
            Assert.That(character.transform.position.z, Is.LessThan(2.5f));
        }

        [Test]
        public void SetMovementDirection_AgainstAStepWithoutRoomForTheHead_StaysOnTheFloor() {
            CreateBlock(new Vector3(0f, 0.125f, 6f), new Vector3(10f, 0.25f, 10f));
            CreateCeiling(STANDING_HEIGHT + 0.1f);
            CreateCharacter(Vector3.zero);
            character.Direction = Vector3.forward;

            var top = Move(1.5f);

            Assert.That(top, Is.LessThan(0.02f));
            Assert.That(character.transform.position.z, Is.EqualTo(1f - RADIUS).Within(TOLERANCE));
        }

        [Test]
        public void SetMovementDirection_AgainstStairs_ReachesTheTop() {
            const int STEPS = 8;
            const float RISE = 0.2f;
            for (var i = 1; i <= STEPS; i++)
                CreateBlock(new Vector3(0f, RISE * i / 2f, 5.7f + 0.3f * i), new Vector3(10f, RISE * i, 10f));
            CreateCharacter(Vector3.zero);
            character.Direction = Vector3.forward;

            Move(3f);

            Assert.That(character.transform.position.y, Is.EqualTo(RISE * STEPS).Within(TOLERANCE));
        }

        [TestCase(30f, true)]
        [TestCase(50f, true)]
        [TestCase(60f, false)]
        public void SetMovementDirection_AgainstASlope_ClimbsItUpToTheMaximumAngle(float angle, bool isClimbed) {
            CreateSlope(angle);
            CreateCharacter(Vector3.zero);
            character.Direction = Vector3.forward;

            Move(2f);

            Assert.That(character.transform.position.y > 1f, Is.EqualTo(isClimbed));
        }

        // What it cannot climb stops it, without lifting it and dropping it again in each frame.
        [TestCase(60f)]
        [TestCase(80f)]
        public void SetMovementDirection_AgainstATooSteepSlope_StaysOnTheFloor(float angle) {
            CreateSlope(angle);
            CreateCharacter(Vector3.zero);
            character.Direction = Vector3.forward;

            var top = Move(2f);

            Assert.That(top, Is.LessThan(0.02f));
        }

        [TestCase(0.06f, 0.2f)]
        [TestCase(0.03f, 0.3f)]
        public void SetMovementDirection_AgainstAWallWithASkirtingBoard_StaysOnTheFloor(float depth, float height) {
            CreateBlock(new Vector3(0f, 1.5f, 3f), new Vector3(10f, 3f, 2f));
            CreateBlock(new Vector3(0f, height / 2f, 2f - depth / 2f), new Vector3(10f, height, depth));
            CreateCharacter(Vector3.zero);
            character.Direction = Vector3.forward;

            var top = Move(2f);

            Assert.That(top, Is.LessThan(0.02f));
            Assert.That(character.transform.position.z, Is.EqualTo(2f - RADIUS).Within(depth + TOLERANCE));
        }

        [Test]
        public void Tick_StandingOnASlope_DoesNotSlide() {
            CreateSlope(45f);
            CreateCharacter(Vector3.zero);
            character.Direction = Vector3.forward;
            Move(1.5f);
            character.Direction = Vector3.zero;
            Move(0.5f);
            var start = character.transform.position;

            Move(2f);

            Assert.That(start.y, Is.GreaterThan(1f));
            Assert.That(Vector3.Distance(character.transform.position, start), Is.LessThan(TOLERANCE));
        }

        // The floor and the wall send the character against each other, so it has to follow the line where they meet.
        [TestCase(10f, 90f)]
        [TestCase(40f, 90f)]
        [TestCase(0f, 70f)]
        [TestCase(0f, 110f)]
        public void SetMovementDirection_DiagonalToAWall_SlidesAlongIt(float floorAngle, float wallAngle) {
            var floorRotation = Quaternion.Euler(0f, 0f, -floorAngle);
            var wallRotation = Quaternion.Euler(0f, 0f, 90f - wallAngle);
            level[0].transform.SetPositionAndRotation(floorRotation * Vector3.down * 0.5f, floorRotation);
            var wallFoot = new Vector3(1.5f, -1.5f * Mathf.Tan(floorAngle * Mathf.Deg2Rad), 0f);
            CreateBlock(wallFoot + wallRotation * new Vector3(0.5f, 2.5f, 0f), new Vector3(1f, 7f, 60f), wallRotation);
            CreateCharacter(Vector3.up * 0.3f);
            character.Direction = Vector3.right;
            Move(1.5f);
            character.Direction = new Vector3(1f, 0f, 1f).normalized;
            Move(0.5f);
            var start = character.transform.position.z;

            Move(1f);

            Assert.That(character.transform.position.z - start, Is.EqualTo(3f * character.Direction.z).Within(TOLERANCE));
        }
        #endregion

        #region Crouch
        [Test]
        public void SetCrouch_UnderALowCeiling_StaysCrouchedUntilItLeaves() {
            CreateCeiling(1.2f, 2f, 4f);
            CreateCharacter(Vector3.zero);
            character.IsCrouchHeld = true;
            character.Direction = Vector3.forward;
            Move(1.2f);
            character.IsCrouchHeld = false;
            character.Direction = Vector3.zero;
            Move(1f);
            var positionUnder = character.transform.position.z;
            var heightUnder = character.Height;

            character.Direction = Vector3.forward;
            Move(1.5f);

            Assert.That(positionUnder, Is.InRange(2f, 4f));
            Assert.That(heightUnder, Is.EqualTo(CROUCHED_HEIGHT).Within(0.001f));
            Assert.That(character.transform.position.z, Is.GreaterThan(4f + RADIUS));
            Assert.That(character.Height, Is.EqualTo(STANDING_HEIGHT).Within(0.001f));
        }

        [Test]
        public void SetMovementDirection_StandingAgainstALowCeiling_StaysOut() {
            CreateCeiling(1.2f, 2f, 4f);
            CreateCharacter(Vector3.zero);
            character.Direction = Vector3.forward;

            Move(1.5f);

            Assert.That(character.transform.position.z, Is.EqualTo(2f - RADIUS).Within(TOLERANCE));
        }

        [Test]
        public void SetCrouch_PressedAndReleased_ReportsBothEnds() {
            CreateCharacter(Vector3.zero);

            character.IsCrouchHeld = true;
            Move(1f);
            var crouched = character.CrouchProgress;
            character.IsCrouchHeld = false;
            Move(1f);

            Assert.That(crouched, Is.EqualTo(1f));
            Assert.That(character.CrouchProgress, Is.EqualTo(0f));
        }
        #endregion

        #region Private methods
        private void CreateCharacter(Vector3 position, float? speed = null, bool isBox = false) {
            var gameObject = new GameObject { layer = 2 };
            gameObject.transform.position = position;
            if (isBox) {
                var box = gameObject.AddComponent<BoxCollider>();
                box.size = new Vector3(RADIUS * 2f, STANDING_HEIGHT, RADIUS * 2f);
                box.center = Vector3.up * STANDING_HEIGHT / 2f;
            } else {
                var capsule = gameObject.AddComponent<CapsuleCollider>();
                capsule.radius = RADIUS;
                capsule.height = STANDING_HEIGHT;
                capsule.center = Vector3.up * STANDING_HEIGHT / 2f;
            }

            Physics.SyncTransforms();
            character = gameObject.AddComponent<TestCharacter>();
            character.StartSpeed = speed;
            character.Begin();
        }

        private void CreateBlock(Vector3 center, Vector3 size, Quaternion? rotation = null) {
            var block = GameObject.CreatePrimitive(PrimitiveType.Cube);
            block.transform.SetPositionAndRotation(center, rotation ?? Quaternion.identity);
            block.transform.localScale = size;
            level.Add(block);
        }

        private void CreateCeiling(float height, float start = -5f, float end = 5f) {
            CreateBlock(new Vector3(0f, height + 0.5f, (start + end) / 2f), new Vector3(10f, 1f, end - start));
        }

        private void CreateSlope(float angle) {
            var rotation = Quaternion.Euler(-angle, 0f, 0f);
            CreateBlock(Vector3.forward + rotation * new Vector3(0f, -0.5f, 10f), new Vector3(10f, 1f, 20f), rotation);
        }

        // Returns how high the jump was.
        private float Jump(float holdTime) {
            var start = character.transform.position.y;
            character.IsJumpHeld = true;
            var top = Move(holdTime);
            character.IsJumpHeld = false;
            return Mathf.Max(top, Move(1.5f)) - start;
        }

        // Returns the highest point of the way. The collider of the character is not synchronized on purpose: in a game it is
        // also late, because the physics only follows the transforms at its own pace.
        private float Move(float seconds) {
            var top = character.transform.position.y;
            for (var i = 0; i < Mathf.RoundToInt(seconds / DELTA_TIME); i++) {
                character.Tick(DELTA_TIME);
                top = Mathf.Max(top, character.transform.position.y);
            }
            return top;
        }
        #endregion

        private class TestCharacter : KinematicController {
            // Public properties
            public float? StartSpeed { get; set; }
            public Vector3 Direction { get; set; }
            public bool IsJumpHeld { get; set; }
            public bool IsCrouchHeld { get; set; }
            public int Jumps { get; private set; }
            public float CrouchProgress { get; private set; }
            public new bool IsGrounded => base.IsGrounded;
            public float Height => GetComponent<CapsuleCollider>().height;

            #region Public methods
            public void Begin() {
                Invoke("Awake");
                Invoke("Start");
            }
            #endregion

            #region Protected methods
            protected override void OnAwake() {
                OnJumped += () => Jumps++;
                OnCrouching += progress => CrouchProgress = progress;
                if (StartSpeed.HasValue)
                    SetMovementSpeed(StartSpeed.Value);
            }

            protected override void OnUpdate(float deltaTime) {
                SetMovementDirection(Direction);
                SetJump(IsJumpHeld);
                SetCrouch(IsCrouchHeld);
            }
            #endregion

            #region Private methods
            private void Invoke(string method) {
                typeof(KinematicController).GetMethod(method, BindingFlags.NonPublic | BindingFlags.Instance).Invoke(this, null);
            }
            #endregion
        }
    }
}
