using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Board
{
    public class TilesRoute : MonoBehaviour
    {
        Transform[] childObjects;
        public List<Transform> childTileList = new List<Transform>();

        void Awake()
        {
            GetTilesList(); 
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.red;
            GetTilesList();

            for (int i = 0; i < childTileList.Count; i++)
            {
                Vector3 currentPos = childTileList[i].position;
                if (i > 0)
                {
                    Vector3 prevPos = childTileList[i - 1].position;
                    Gizmos.DrawLine(prevPos, currentPos);
                }
            }
        }

        private void GetTilesList()
        {
            childTileList.Clear();
         
            for (int i = 0; i < transform.childCount; i++)
            {
                Transform child = transform.GetChild(i);
                childTileList.Add(child);
            }
        }
    }
}

