using System;
using UnityEngine;
using Photon.Pun;
using Photon.Realtime;

namespace Game.Board
{
    public class DiceManager : MonoBehaviourPunCallbacks
    {
        public static event Action<int> OnDiceRolled;
        public event EventHandler OnDiceLanded;

        Rigidbody rb;
        bool hasLanded;
        bool thrown;
        Vector3 initialPosition;

        public int diceValue;
        public DiceSide[] diceSdies;

        void Start()
        {
            rb = GetComponent<Rigidbody>();
            initialPosition = transform.position;
            rb.useGravity = false;
        }

        public void OnRollDiceButtonClicked()
        {
            if (!photonView.IsMine || thrown || hasLanded) return;
            RollDice();
        }

        void Update()
        {
            if (!photonView.IsMine) return;

            if (rb.IsSleeping() && !hasLanded && thrown)
            {
                hasLanded = true;
                rb.useGravity = false;
                rb.isKinematic = true;
                DiceNumberCheck();

                OnDiceLanded?.Invoke(this, EventArgs.Empty);
            }
            else if (rb.IsSleeping() && hasLanded && diceValue == 0)
            {
                RollAgain();
            }
        }

        public void RollDice()
        {
                thrown = true;
                rb.useGravity = true;

                //Rolling rotation speed
                Vector3 torque = new Vector3(
                UnityEngine.Random.Range(0, 1000),
                UnityEngine.Random.Range(0, 1000),
                UnityEngine.Random.Range(0, 1000)
                );

                rb.AddTorque(torque);

                // Send roll command to other players
                photonView.RPC("SyncRoll", RpcTarget.Others, torque);
        }

        public void ResetDice()
        {
            transform.position = initialPosition;
            thrown = false;
            hasLanded = false;
            rb.useGravity = false;
            rb.isKinematic = false;

            // Sync reset across network
            photonView.RPC("SyncReset", RpcTarget.Others);
        }

        void RollAgain()
        {
            ResetDice();
            thrown = true;
            rb.useGravity = true;

            Vector3 torque = new Vector3(
            UnityEngine.Random.Range(0, 1000),
            UnityEngine.Random.Range(0, 1000),
            UnityEngine.Random.Range(0, 1000)
            );

            rb.AddTorque(torque);

            // Send roll command again
            photonView.RPC("SyncRoll", RpcTarget.Others, torque);
        }

        void DiceNumberCheck()
        {
            diceValue = 0;
            foreach (DiceSide side in diceSdies)
            {
                if (side.OnGround())
                {
                    diceValue = side.sideValue;
                    Debug.Log(diceValue + " has been rolled!");
                    OnDiceRolled?.Invoke(diceValue); 
                }
            }
        }

        // --- PHOTON RPC METHODS ---

        [PunRPC]
        void SyncRoll(Vector3 torque)
        {
            rb.useGravity = true;
            rb.AddTorque(torque);
        }

        [PunRPC]
        void SyncReset()
        {
            transform.position = initialPosition;
            thrown = false;
            hasLanded = false;
            rb.useGravity = false;
            rb.isKinematic = false;
        }

        public PhotonView GetPhotonView()
        {
            return photonView;
        }

        public bool GetHasLanded()
        {
            return hasLanded;
        }
    }
}
