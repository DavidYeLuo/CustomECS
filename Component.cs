using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace CustomECS
{
    public class Component<T> where T : struct
    {
        private int[] sparseArray;
        public Entity[] packedArray;
        T[] data;
        public int size;
        public Component(int capacity)
        {
            sparseArray = new int[capacity];
            for (int i = 0; i < capacity; i++)
            {
                sparseArray[i] = -1;
            }
            packedArray = new Entity[capacity];
            data = new T[capacity];
            size = 0;
        }
        public void Add(Entity entity)
        {
            packedArray[size] = entity;
            sparseArray[entity.id] = size;
            data[size] = default;
            size++;
        }
        public void Add(Entity entity, T data)
        {
            packedArray[size] = entity;
            sparseArray[entity.id] = size;
            this.data[size] = data;
            size++;
        }
        public void Remove(Entity entity)
        {
            int packedIndex = sparseArray[entity.id];
            if (packedIndex < 0)
            {
                Debug.LogError("Error: Entity not found");
            }
            packedArray[packedIndex] = packedArray[size - 1];

            sparseArray[entity.id] = -1;
            sparseArray[packedArray[size - 1].id] = packedIndex;
            size--;
        }
        public void Print()
        {
            ArrayPrinter.Print<int>(sparseArray, sparseArray.Length, "SparseArray");
            ArrayPrinter.Print<Entity>(packedArray, size, "PackedArray");
        }
    }
}
