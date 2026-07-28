using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Board
{
    public class DiceSide : MonoBehaviour
    {
        bool onGround;
        public int sideValue;

        private void OnTriggerStay(Collider other)
        {
            if(other.tag == "BattleGround")
            {
                onGround = true;
            }
        }

        private void OnTriggerExit(Collider other)
        {
            if (other.tag == "BattleGround")
            {
                onGround = false;
            }
        }

        public bool OnGround()
        {
            return onGround;
        }
    }
}

