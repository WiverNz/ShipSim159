using System.Collections;
using NUnit.Framework;
using ShipSimulator.Physics;
using ShipSimulator.Visuals;
using UnityEngine;
using UnityEngine.TestTools;

namespace ShipSimulator.Tests
{
    public sealed class VolgoBaltEquipmentTests
    {
        [UnityTest]
        public IEnumerator ExistingPrefabMovesPairedCoversAndThreeSteeringStocks()
        {
            var root = Object.Instantiate(VesselCatalogue.Load().Find("volgobalt-295ar").prefab);
            try
            {
                var ship = root.GetComponent<ShipPhysicsController>();
                var deck = root.GetComponent<VolgoBaltEquipment>();
                Assert.That(root.GetComponentInChildren<LODGroup>().lodCount, Is.EqualTo(3));
                ship.ManualStepping = true;
                ship.Body.useGravity = false;
                ship.Body.constraints = RigidbodyConstraints.FreezeAll;
                ship.RestoreVoyage(new ShipSimulator.Persistence.VoyageSave
                {
                    vesselId = "volgobalt-295ar",
                    shaftRps = new[] { 2f, -1f }
                });
                Assert.That(ship.CurrentMassKg, Is.EqualTo(4760000));
                Assert.That(ship.ShaftRpm(0), Is.EqualTo(120).Within(.1));
                Assert.That(ship.ShaftRpm(1), Is.EqualTo(-60).Within(.1));
                ship.SetTankPreset(3);
                Assert.That(ship.CurrentMassKg, Is.EqualTo(4312000).Within(.5f));
                ship.ToggleCover(0);
                ship.SetLoadingCommand(0, -1);
                ship.SetRudderCommand(1);
                Vector3 closed = deck.covers[0].localPosition;
                Quaternion rest = deck.steering[0].localRotation;
                float initial = ship.CompartmentMassKg(0);
                for (int i = 0; i < 920; i++) ship.Simulate(.1f);
                yield return null;
                yield return null;
                Assert.That(ship.CompartmentMassKg(0), Is.LessThan(initial));
                Assert.That(Vector3.Distance(closed, deck.covers[0].localPosition), Is.GreaterThan(19));
                Assert.That(deck.steering.Length, Is.EqualTo(3));
                foreach (var stock in deck.steering)
                    Assert.That(Quaternion.Angle(rest, stock.localRotation), Is.EqualTo(35).Within(.1));
            }
            finally { Object.Destroy(root); }
        }
    }
}
