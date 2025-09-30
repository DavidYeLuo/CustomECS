using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using CustomECS;

namespace PlaygroundThree
{
    public struct Movement
    {
        Vector3 position;
        Vector3 wishDirection;
        Vector3 velocity;
        Vector3 speed;
        public override string ToString()
        {
            string msg = "[";
            msg += "position: " + position + ", ";
            msg += "wishDirection: " + wishDirection + ", ";
            msg += "velocity: " + velocity + ", ";
            msg += "speed: " + speed;
            msg += "]";
            return msg;
        }
    }

    public struct Health
    {
        int currentHealth;
        int maxHealth;
    }
    public class Playground : MonoBehaviour
    {
        private void Start()
        {
            ECS ecs = new ECS();
            ecs.RegisterComponent<Movement>();
            ecs.RegisterComponent<Health>();
            ecs.AddComponent<Movement>(new Entity() { id = 10 }, new Movement());
            ecs.AddComponent<Movement>(new Entity() { id = 11 }, new Movement());
            ecs.AddComponent<Movement>(new Entity() { id = 12 }, new Movement());
            // ecs.RemoveComponent<Movement>(new Entity() { id = 10 });
            ecs.PrintComponent<Movement>();

            ecs.AddComponent<Health>(new Entity() { id = 10 }, new Health());
            ecs.LoadComponent<Movement>(0);
            ecs.AndQuery<Health>(0, 1);
            Debug.Log("Printing buffer");
            ecs.PrintBuffer(1);
        }
    }
}
