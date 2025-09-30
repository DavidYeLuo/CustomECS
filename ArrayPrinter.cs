using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace CustomECS
{
    public static class ArrayPrinter
    {
        public static void Print<T>(T[] arr, int size, string name)
        {
            string msg = "";

            msg += "[";
            for (int i = 0; i < size; i++)
            {
                msg += arr[i];
                if (i != size - 1)
                    msg += ", ";
            }
            msg += "]";
            Debug.Log(name + ":");
            Debug.Log(msg);

        }
    }
}
