using System.Linq;
using NUnit.Framework;
using ShipSimulator.Physics;
using UnityEngine;

namespace ShipSimulator.Tests
{
    public sealed class VolgoneftTests
    {
        [TestCase(0, 1502000, .06f, 1.82f)]
        [TestCase(1, 4402000, 1.99f, 2.98f)]
        [TestCase(2, 6513000, 3.54f, 3.62f)]
        public void Loading_FloatsAtBothReferenceMarks(int preset, int mass, float bow, float stern)
        {
            var data = VesselFixtures.Load(VesselFixtures.VolgoneftFile);
            var state = LoadingModel.Initial(data, preset == 2 ? 1 : 0);
            if (preset == 1) state.massKg = data.loading.compartments.Select(c => c.ballastedKg).ToArray();
            var p = VesselParameters.Create(data, state);
            Assert.That(p.Mass, Is.EqualTo(mass).Within(1));
            Assert.That(p.HydrostaticRange, Is.EqualTo(HydrostaticRange.Supported));
            Assert.That(p.DraftAt(p.Lpp / 2), Is.EqualTo(bow).Within(.1));
            Assert.That(p.DraftAt(-p.Lpp / 2), Is.EqualTo(stern).Within(.1));
            Assert.That(p.Equilibrium.VolumeM3 * p.Rho, Is.EqualTo(mass).Within(10));
        }

        [Test]
        public void Transfer_ConservesMassAndShiftsCentreAcrossDeck()
        {
            var data = VesselFixtures.Load(VesselFixtures.VolgoneftFile);
            var tanks = data.loading.compartments.Where(c => c.kind == "cargo").ToArray();
            Assert.That(tanks.Length, Is.EqualTo(12));
            Assert.That(tanks.Sum(c => c.volumeM3), Is.EqualTo(6562));
            var state = LoadingModel.Initial(data, .5f);
            float before = LoadingModel.Payload(state);
            Assert.That(LoadingModel.Transfer(data, state, 0, 1, 100000), Is.EqualTo(100000));
            var p = VesselParameters.Create(data, state);
            Assert.That(LoadingModel.Payload(state), Is.EqualTo(before).Within(.5));
            Assert.That(p.CentreOfMassLocalM.x, Is.Positive);
            Assert.That(p.FreeSurfaceMoment, Is.Positive);
            Assert.That(LoadingModel.Transfer(data, state, 1, 12, 1000), Is.Zero);
            state.commands[2] = state.commands[3] = 1;
            LoadingModel.Step(data, state, 60, true);
            Assert.That(LoadingModel.Payload(state) - before, Is.EqualTo(11250).Within(1));
        }

        [TestCase(-1)]
        [TestCase(1)]
        public void SteadyCircle_UsesLocalSpeedAndYaw(int sign)
        {
            var p = VesselFixtures.Parameters(VesselFixtures.VolgoneftFile);
            var sim = new ManoeuvringSimulator(p);
            sim.Restore(20 / 3.6f, 0, 0, 0, new[] { p.RatedRps, p.RatedRps });
            sim.SetEngineCommands(1);
            sim.RudderCommand = sign;
            for (int i = 0; i < 30000; i++) sim.Step(.04f);
            Assert.That(2 * sim.GroundVelocity.magnitude / (sign * sim.YawRate), Is.EqualTo(1.86 * p.Lpp).Within(36));
        }

        [Test]
        public void FullReverse_StopsWithinHandbookEnvelope()
        {
            var p = VesselFixtures.Parameters(VesselFixtures.VolgoneftFile);
            var sim = new ManoeuvringSimulator(p);
            sim.Restore(20.4f / 3.6f, 0, 0, 0, new[] { p.RatedRps, p.RatedRps });
            sim.SetEngineCommands(-1);
            while (sim.SurgeSpeed > 0 && sim.TimeS < 300) sim.Step(.04f);
            Assert.That(sim.TimeS, Is.EqualTo(222).Within(33.3));
            Assert.That(sim.Position.y, Is.EqualTo(660).Within(99));
            Assert.That(sim.Model.BowThruster.BollardThrustN, Is.EqualTo(8826).Within(25));
        }
    }
}
