using System.Collections;
using UnityEngine;

///summary
///
/// This is the single mode Board Player
/// 
///summary
namespace Game.Board
{
    public class Chess : MonoBehaviour
    {
        public TilesRoute currentRoute;
        int routePosition;
        public int rolledNumber;
        bool isMoving;
        public TileInfoUI tileInfoUI;
        public Vector3 startPoint;

        int money;


        void Start()
        {
            DiceManager.OnDiceRolled += OnDiceRolled; 
        }

        void OnDestroy()
        {
            DiceManager.OnDiceRolled -= OnDiceRolled; 
        }

        public void InitializePlayer(Vector3 startpoint, int startMoney)
        {
            money = startMoney;
            startPoint=startpoint;
        }




        void OnDiceRolled(int number)
        {
            if (!isMoving)
            {
                rolledNumber = number;
                Debug.Log("Chess received dice roll: " + rolledNumber);
                StartCoroutine(MoveOnBoard());
            }
        }

        IEnumerator MoveOnBoard()
        {
            if (isMoving) yield break;
            isMoving = true;

            while (rolledNumber > 0)
            {
                routePosition++;
                routePosition %= currentRoute.childTileList.Count;

                Vector3 nextPos = currentRoute.childTileList[routePosition].position;
                while (MoveToNextTile(nextPos)) { yield return null; }

                yield return new WaitForSeconds(0.2f);
                rolledNumber--;
            }

            isMoving = false;

            /// <summary>
            /// Get Tile information and display UI from this function
            /// It is only displaying tile name currently
            /// </summary>
            Transform currentTileTransform = currentRoute.childTileList[routePosition];
            TileVisualizer visualizer = currentTileTransform.GetComponent<TileVisualizer>();

            if (visualizer != null && tileInfoUI != null)
            {
                int number = visualizer.tileNumber;
                TilesData data = TileCSVReader.Instance.tilesdata.Find(t => t.Number == number);
                if (data != null)
                {
                    Debug.Log($"[Chess] Landed on Tile #{number}: {data.TileName}");
                    tileInfoUI.ShowTileUI(visualizer);
                }
            }
        }

        bool MoveToNextTile(Vector3 goal)
        {
            return goal != (transform.position = Vector3.MoveTowards(transform.position, goal, 10f * Time.deltaTime));
        }
    }
}
