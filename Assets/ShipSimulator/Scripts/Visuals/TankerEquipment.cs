using ShipSimulator.Physics;
using UnityEngine;

namespace ShipSimulator.Visuals
{
    [RequireComponent(typeof(ShipPhysicsController))]
    public sealed class TankerEquipment : MonoBehaviour
    {
        public Transform[] screws, rudders, anchors;
        public AudioClip wash;
        private ShipPhysicsController ship;
        private readonly Quaternion[] rest = new Quaternion[2];
        private AudioSource tunnel;
        private Light[] lights;
        public int Generators { get; private set; } = 3;
        public bool Emergency { get; private set; }
        public bool Lighting { get; private set; }
        public int Pumps { get; private set; } = 2;
        public int AvailableKw => 100 * Generators + (Emergency && Generators == 0 ? 50 : 0);
        public int PumpKw => Pumps == 3 ? 32 : Pumps * 125;
        public int AuxiliaryKw => (Lighting ? 5 : 0) + (Mathf.Abs(ship.BowThrusterCommand) > .01f ? 70 : 0);
        public void CycleGenerators() => Generators = (Generators + 1) % 4;
        public void CyclePumps() => Pumps = (Pumps + 1) % 4;
        public void ToggleEmergency() => Emergency = !Emergency;
        public void ToggleLights() => Lighting = !Lighting;

        private void Awake()
        {
            ship = GetComponent<ShipPhysicsController>();
            for (int i = 0; i < 2; i++) rest[i] = rudders[i].localRotation;
            lights = GetComponentsInChildren<Light>(true);
            tunnel = gameObject.AddComponent<AudioSource>();
            tunnel.clip = wash;
            tunnel.loop = true;
            tunnel.volume = 0;
        }

        private void LateUpdate()
        {
            if (ship.Data == null) return;
            for (int i = 0; i < 2; i++)
            {
                screws[i].Rotate(transform.forward, ship.ShaftRpm(i) * (i == 0 ? 6 : -6) * Time.deltaTime, Space.World);
                rudders[i].localRotation = rest[i];
                rudders[i].Rotate(transform.up, -ship.RudderAngleDeg, Space.World);
            }
            var gear = ship.GroundTackle;
            if (gear != null)
                for (int i = 0; i < anchors.Length; i++)
                {
                    anchors[i].gameObject.SetActive(gear.Phase(i) != AnchorPhase.Lost);
                    anchors[i].position = gear.Phase(i) == AnchorPhase.Stowed ? gear.HawseWorld(i) : gear.ShackleWorld(i);
                }
            foreach (var light in lights) light.enabled = Lighting && AvailableKw >= 5;
            tunnel.volume = .35f * Mathf.Abs(ship.BowThrusterOutput);
            if (tunnel.volume > .001f && !tunnel.isPlaying) tunnel.Play();
            if (tunnel.volume <= .001f && tunnel.isPlaying) tunnel.Stop();
        }
    }
}
