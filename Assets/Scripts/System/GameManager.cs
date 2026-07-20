using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.UI;

namespace com.Goosebump.Prototype
{
    public class GameManager : MonoBehaviour
    {
        [SerializeField] private Toggle spawnToggle;
        [SerializeField] private Button beginBattleButton;
        [SerializeField] private Transform poolParent, islandCenter;
        [SerializeField] private Ally unitPrefab;
        [SerializeField] private Turret tower;
        [SerializeField] private Vector3 boundsCenter, boundsSize;

        private ObjectPool<Ally> unitPool;
        private List<Ally> spawnedAllies = new();

        private int defaultCount = 3, maxCount = 6, allyCount;
        private bool battleStarted;
        public bool BattleStarted => battleStarted;

        private const int minUnits = 3;

        public static event Action<bool> GameResult;

        void OnEnable()
        {
            InputManager.OnHit += ProcessHit;
            Character.OnDie += CheckWinCondition;
        }

        void OnDisable()
        {
            InputManager.OnHit -= ProcessHit;
            Character.OnDie -= CheckWinCondition;
        }

        void Start()
        {
            unitPool = new(
                            InstantiateUnit,
                            GetUnit,
                            ReleaseUnit,
                            DestroyUnit,
                            false, defaultCount, maxCount);
            
            spawnToggle.interactable = unitPool.CountActive <= minUnits - 1;
        }

        #region Pool Functions

        private Ally InstantiateUnit() => Instantiate(unitPrefab, poolParent);

        private void GetUnit(Ally unit) => unit.gameObject.SetActive(true);

        private void ReleaseUnit(Ally unit) => unit.gameObject.SetActive(false);

        private void DestroyUnit(Ally unit) => Destroy(unit.gameObject);

        #endregion

        //Disables spawning of units if active player units are more than 2 i.e. 3
        private void ToggleCharacterSpawnFunction()
        {
            spawnToggle.interactable = unitPool.CountActive <= minUnits - 1;
            spawnToggle.isOn = unitPool.CountActive <= minUnits - 1;
        }

        private void SpawnUnit(Vector3 spawnPos)
        {
            //Make sure they cannot be spawned within island bounds
            Bounds noSpawnBounds = new(boundsCenter, boundsSize);

            if (noSpawnBounds.Contains(spawnPos))
                return;

            //Spawn Units
            Ally ally = unitPool.Get();

            ally.Warp(spawnPos);
            
            Vector3 lookDir = islandCenter.position - spawnPos;
            lookDir.y = 0;

            ally.transform.rotation = Quaternion.LookRotation(lookDir);

            spawnedAllies.Add(ally);
            allyCount++;

            if(battleStarted)
            {
                ally.BeginAttack(tower, spawnedAllies.Count - 1, spawnedAllies.Count);
            }

            // Make sure character spawning is disabled after 3 units are spawned
            ToggleCharacterSpawnFunction();
        }

        private void ProcessHit(RaycastHit hitPoint)
        {
            if(spawnToggle.isOn)
            {
                SpawnUnit(hitPoint.point);
            }
        }

        //On-Click Event
        public void BeginAttack()
        {
            if(spawnedAllies == null || spawnedAllies.Count <= 0)
            {
                WarningMessage.Instance.DisplayWarningMessage("No Units to move");
                return;
            }

            beginBattleButton.interactable = false;
            battleStarted = true;

            for (int i = 0; i < spawnedAllies.Count; i++)
            {
                spawnedAllies[i].BeginAttack(tower, i, spawnedAllies.Count);
            }
        }

        private void CheckWinCondition(Team team)
        {
            if (team == Team.Ally)
                allyCount--;

            if(allyCount == 0)
            {
                spawnToggle.interactable = spawnToggle.isOn = false;
                GameResult?.Invoke(false);
            }

            if(!tower.isAlive)
            {
                spawnToggle.interactable = spawnToggle.isOn = false;
                GameResult?.Invoke(true);
            }
        }

        // private void OnDrawGizmos()
        // {
        //     Gizmos.color = Color.red;
        //     Gizmos.DrawWireCube(boundsCenter, boundsSize);
        // }
    }
}