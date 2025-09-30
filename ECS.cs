using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace CustomECS
{
    public class ECS
    {
        public readonly int MAX_ENTITY;
        public readonly int MAX_COMPONENT;
        public readonly int MAX_BUFFERS;

        Dictionary<System.Type, object> typeComponents; // Maps type to their corresponding Component
        Dictionary<System.Type, bool[]> entityComponent; // Used to search if entity has a component
        private int componentSize;

        // Buffers that user can use
        private Entity[,] retBuffer; // (bufferId, bufferIndex)
        private int[] bufferSize;
        private int numOfBuffers; // How many buffer to allocate for the current application

        public ECS(int MAX_ENTITY = 16, int MAX_COMPONENT = 16, int MAX_BUFFERS = 16)
        {
            this.MAX_ENTITY = MAX_ENTITY;
            this.MAX_COMPONENT = MAX_COMPONENT;
            this.MAX_BUFFERS = MAX_BUFFERS;
            typeComponents = new Dictionary<System.Type, object>();
            entityComponent = new Dictionary<System.Type, bool[]>();
            numOfBuffers = MAX_BUFFERS;
            retBuffer = new Entity[numOfBuffers, MAX_ENTITY];
            bufferSize = new int[numOfBuffers];
            componentSize = 0;
        }
        public void RegisterComponent<T>() where T : struct
        {
            if (typeComponents.ContainsKey(typeof(T)))
                Debug.LogError("Component already registered");
            typeComponents[typeof(T)] = new Component<T>(MAX_ENTITY);
            entityComponent[typeof(T)] = new bool[MAX_ENTITY];
            componentSize++;
        }
        public void AddComponent<T>(Entity entity) where T : struct
        {
            Component<T> component = (Component<T>)typeComponents[typeof(T)];
            component.Add(entity);

            bool[] array = entityComponent[typeof(T)];
            array[entity.id] = true;
        }
        public void AddComponent<T>(Entity entity, T data) where T : struct
        {
            Component<T> component = (Component<T>)typeComponents[typeof(T)];
            component.Add(entity, data);

            bool[] array = entityComponent[typeof(T)];
            array[entity.id] = true;
        }
        public void RemoveComponent<T>(Entity entity) where T : struct
        {
            Component<T> component = (Component<T>)typeComponents[typeof(T)];
            component.Remove(entity);

            bool[] array = entityComponent[typeof(T)];
            array[entity.id] = false;
        }
        public void LoadComponent<T>(int bufferId) where T : struct
        {
            Component<T> component = (Component<T>)typeComponents[typeof(T)];
            int size = component.size;
            for (int i = 0; i < size; i++)
            {
                retBuffer[bufferId, i] = component.packedArray[i];
            }
            bufferSize[bufferId] = size;
        }
        public void AndQuery<T>(int comparedBuffer, int retBufferId) where T : struct
        {
            Component<T> component = (Component<T>)typeComponents[typeof(T)];
            int size = bufferSize[comparedBuffer];
            int retSize = 0;

            bool[] componentInfo = entityComponent[typeof(T)];
            for (int i = 0; i < size; i++)
            {
                Entity current = retBuffer[comparedBuffer, i];
                if (componentInfo[current.id])
                {
                    retBuffer[retBufferId, retSize] = current;
                    retSize++;
                }
            }
            bufferSize[retBufferId] = retSize;
        }
        public void PrintComponent<T>() where T : struct
        {
            Component<T> component = (Component<T>)typeComponents[typeof(T)];
            component.Print();
        }
        public void PrintBuffer(int bufferId)
        {
            for (int i = 0; i < bufferSize[bufferId]; i++)
            {
                Debug.Log(retBuffer[bufferId, i]);
            }
        }
    }
}
