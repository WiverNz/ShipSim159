using ShipSimulator.Physics;
using UnityEngine;

namespace ShipSimulator.Visuals
{
    [RequireComponent(typeof(ShipPhysicsController))]
    public sealed class VolgoBaltEquipment : MonoBehaviour
    {
        public Transform[] screws, steering, covers, cargo;
        private ShipPhysicsController ship;
        private readonly Quaternion[] rest = new Quaternion[3];
        private readonly Vector3[] shut = new Vector3[4], empty = new Vector3[4];

        private void Awake()
        {
            ship = GetComponent<ShipPhysicsController>();
            for (int i = 0; i < steering.Length; i++) rest[i] = steering[i].localRotation;
            for (int i = 0; i < covers.Length; i++)
            {
                shut[i] = covers[i].localPosition;
                empty[i] = cargo[i].localPosition;
            }
        }

        private void LateUpdate()
        {
            if (!ship.SlidingCovers) return;
            for (int i = 0; i < screws.Length; i++)
                screws[i].Rotate(transform.forward, ship.ShaftRpm(i) * (i == 0 ? 6 : -6) * Time.deltaTime, Space.World);
            for (int i = 0; i < steering.Length; i++)
            {
                steering[i].localRotation = rest[i];
                steering[i].Rotate(transform.up, -ship.RudderAngleDeg, Space.World);
            }
            for (int i = 0; i < covers.Length; i++)
            {
                // Covers 2 and 3 first run under raised covers 1 and 4. Move the stack as a pair.
                float command = ship.CoverTravel[i / 2] * (i < 2 ? 1 : -1);
                float travel = command < 0 ? -.5f * command : command;
                int outer = i < 2 ? 0 : 3;
                int inner = outer ^ 1;
                float paired = Mathf.Clamp01((travel - .06f) / .44f);
                float slide = command > 0 ? Mathf.Clamp01((travel - .5f) * 2) : 0;
                float height = Mathf.Clamp01(travel / .06f) * .63f - .11f * Mathf.Clamp01((travel - .46f) * 25);
                Vector3 stack = Vector3.Lerp(shut[outer], shut[inner], slide);
                covers[i].localPosition = i == outer
                    ? stack + covers[i].parent.InverseTransformVector(transform.up * height)
                    : Vector3.Lerp(shut[inner], stack, paired);
                float fill = ship.CompartmentMassKg(i) / ship.Data.loading.compartments[i].capacityKg;
                cargo[i].gameObject.SetActive(fill > 0);
                cargo[i].localPosition = empty[i] + cargo[i].parent.InverseTransformVector(transform.up * (4.85f * fill));
            }
        }
    }
}
