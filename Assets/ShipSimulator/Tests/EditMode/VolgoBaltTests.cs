using System.Linq;
using NUnit.Framework;
using ShipSimulator.Physics;
using UnityEngine;

namespace ShipSimulator.Tests
{
    public sealed class VolgoBaltTests
    {
        private VesselData data;

        [SetUp]
        public void SetUp() => data = VesselFixtures.Load(VesselFixtures.VolgoBaltFile);

        [Test]
        public void SummerAndRiverLoadLinesRoundTripWithoutChangingSharedDensity()
        {
            var sea = VesselParameters.Create(data);
            var river = LoadingModel.River(data);
            river.coverTarget = Vector2.up;
            river.coverTravel = Vector2.up * .5f;
            var saved = JsonUtility.FromJson<LoadingState>(JsonUtility.ToJson(river.Copy()));
            var fresh = VesselParameters.Create(data, saved);
            Assert.That(saved.coverTravel, Is.EqualTo(river.coverTravel));
            Assert.That(saved.coverTarget, Is.EqualTo(river.coverTarget));
            Assert.That(sea.Mass, Is.EqualTo(4760000));
            Assert.That(fresh.Mass, Is.EqualTo(4312000).Within(.5f));
            Assert.That(sea.Draft, Is.EqualTo(3.85).Within(.02));
            Assert.That(fresh.Draft, Is.EqualTo(3.6).Within(.02));
            Assert.That(fresh.Rho, Is.EqualTo(1000));
            Assert.That(VesselParameters.Create(data).Rho, Is.EqualTo(1025));
            saved.commands[4] = 1;
            LoadingModel.Step(data, saved, 3600, true);
            Assert.That(LoadingModel.Payload(saved), Is.EqualTo(3060000).Within(.5f));
        }

        [Test]
        public void FourHoldsRequireTheCorrespondingCoverAndShareDeadweightWithBallast()
        {
            var spec = data.loading.compartments;
            Assert.That(spec.Where(c => c.kind == "cargo").Sum(c => c.volumeM3), Is.EqualTo(4724));
            Assert.That(spec.Where(c => c.kind == "ballast").Sum(c => c.capacityKg), Is.EqualTo(1663000));
            var state = LoadingModel.Initial(data, 0);
            for (int i = 0; i < 4; i++) state.commands[i] = 1;
            Assert.That(LoadingModel.Step(data, state, 10, true), Is.False);
            state.coverTravel = new Vector2(1, -1);
            LoadingModel.Step(data, state, 10, true);
            Assert.That(state.massKg.Take(4), Is.EqualTo(new float[] { 1800, 0, 0, 1800 }));
            state = LoadingModel.Initial(data, 0);
            state.commands[4] = state.commands[8] = 1;
            LoadingModel.Step(data, state, 900, true);
            Assert.That(LoadingModel.Payload(state), Is.EqualTo(50000).Within(.1));
            var p = VesselParameters.Create(data, state);
            Assert.That(p.CentreOfMassLocalM.x, Is.LessThan(0));
            Assert.That(p.FreeSurfaceMoment, Is.Positive);
        }

        [Test]
        public void TwoJetsAndOneCentreRudderActSeparately()
        {
            var model = new ManoeuvringModel(VesselParameters.Create(data));
            Assert.That(model.RudderNormalForceN.Length, Is.EqualTo(1));
            model.RestoreActuators(.35f, new[] { 4f, 4f });
            var input = new ManoeuvringInput { DepthM = float.PositiveInfinity, RudderCommand = 1 };
            var staticJet = model.Step(input, 0);
            Assert.That(staticJet.PropellerY, Is.Negative);
            Assert.That(staticJet.PropellerN, Is.Positive);
            Assert.That(model.RudderNormalForceN[0], Is.Zero);
            input.ShaftImmersion = new[] { 0f, 1f };
            var oneWet = model.Step(input, 0);
            Assert.That(oneWet.PropellerY, Is.EqualTo(staticJet.PropellerY / 2).Within(.1));
            Assert.That(model.PropellerThrustN[0], Is.Zero);
            input.ShaftImmersion = null;
            input.SurgeSpeed = 4;
            var running = model.Step(input, 0);
            Assert.That(running.RudderN, Is.Positive);
            Assert.That(model.RudderNormalForceN[0], Is.Positive);
            data.rudder.lateralPositionsM[0] = 1;
            Assert.That(VesselDataValidator.TryValidate(data, out _), Is.False);
        }
    }
}
