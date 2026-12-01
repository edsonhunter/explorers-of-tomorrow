using System;
using System.Collections.Generic;
using System.Linq;
using Explores_of_Tomorrow.Controller.Player;
using Explores_of_Tomorrow.Domain.Interfaces;
using Explores_of_Tomorrow.Scripts.Controller.Board;
using Explores_of_Tomorrow.Scripts.Manager;
using Explores_of_Tomorrow.Service.MapCreation;
using Explores_of_Tomorrow.Utils;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Explores_of_Tomorrow.Controller.Board
{
    public class BoardController : MonoBehaviour
    {
        [SerializeField]
        private Transform _mapContainer = null;
        private Transform MapContainer => _mapContainer;

        [SerializeField]
        private PlayerController _player = null;
        private PlayerController Player => _player;

        [SerializeField]
        private ArtifactsController _artifactsController = null;
        public ArtifactsController ArtifactsController => _artifactsController;

        [SerializeField]
        private JoystickController _joystickController = null;
        private JoystickController JoystickController => _joystickController;

        [SerializeField]
        private ActionButtonController _actionButtonController = null;
        private ActionButtonController ActionButtonController => _actionButtonController;

        [SerializeField]
        private RewardModalController _rewardModalController = null;
        public RewardModalController RewardModalController => _rewardModalController;

        [SerializeField]
        private GemsBalanceController _gemsBalanceController = null;

        private MapJsonContainer MapJsonContainer { get; set; }

        public GemsBalanceController GemsBalanceController => _gemsBalanceController;

        private List<TileController> Map { get; set; }
        private GameManager GameManager { get; set; }
        private PrefabManager PrefabManager { get; set; }

        private void Awake()
        {
            GameManager = GameObject.FindWithTag("GameManager").GetComponent<GameManager>();
            PrefabManager = GameObject.FindWithTag("PrefabManager").GetComponent<PrefabManager>();
        }

        private void Start()
        {
            RewardModalController.Init();
            
            LoadArtifacts();
            LoadMap();
            
            if (MapJsonContainer == null)
            {
                return;
            }
            
            GemsBalanceController.Init(Player.Player.Inventory.GemsBalance);
            JoystickController.OnMove += MovePlayer;
            ActionButtonController.OnInteract += Interact;
        }

        private void OnDestroy()
        {
            JoystickController.OnMove -= MovePlayer;
            ActionButtonController.OnInteract -= Interact;
        }

        private void LoadArtifacts()
        {
            ArtifactsController.Init(GameManager.LoadArtifacts());
        }

        private void LoadMap()
        {
            MapJsonContainer = SerializationUtil.Load<MapJsonContainer>("map");
            if (MapJsonContainer == null)
            {
                RewardModalController.ShowWarning();
                return;
            }

            var mapSize = new Vector2(MapJsonContainer.sizeX, MapJsonContainer.sizeY);

            Map = new List<TileController>();
            for (int i = 0; i < mapSize.x; i++)
            {
                for (int j = 0; j < mapSize.y; j++)
                {
                    TileController tile = Instantiate(PrefabManager.BaseTile, new Vector3(i, -j, 0),
                        Quaternion.identity, MapContainer).GetComponent<TileController>();
                    tile.Init(i, j, (TileType) MapJsonContainer.tiles.First(x => x.locX == i && x.locY == j).id, false);
                    Map.Add(tile);

                    //Escolhe locais aleatorios para enterrar os artefatos
                    if (tile.Tile.Type == TileType.Prize)
                    {
                        //Remover comentarios para colocar artefatos em locais aleatorios
                        /*if(tile.Tile.Type == TileType.Dig)
                        if (Random.Range(0, 10) == 5 && ArtifactsController.Artifacts.Count > 1)*/
                        {
                            tile.AddArtifact(ArtifactsController.PlaceArtifact());
                        }
                    }
                }
            }

            var randomTile = Map.Where(x => x.Tile.Type == TileType.Dig || x.Tile.Type == TileType.Prize).OrderBy(item => Random.Range(0, Map.Count - 1));
            Player.Init(GameManager.GetPlayer(), randomTile.First());

            foreach (var tile in Map)
            {
                tile.GenerateNeighbors(Map);
            }
        }

        private void MovePlayer()
        {
            if (Player.Player.IsMovingOrInteracting)
            {
                return;
            }

            var direction = JoystickController.Direction();
            var currentPlayerPos = Player.Player.GridPosition;

            if (direction.x > 0.5f)
            {
                if (currentPlayerPos.x + 1 <= Map.Last().GridPosition.x)
                {
                    currentPlayerPos.x++;
                    Player.Move(Map.First(t => t.GridPosition.x == currentPlayerPos.x && t.GridPosition.y == currentPlayerPos.y), PlayerController.Direction.Right);
                    return;
                }
            }

            if (direction.x < -0.5f)
            {
                if (currentPlayerPos.x - 1 > 0)
                {
                    currentPlayerPos.x--;
                    Player.Move(Map.First(t => t.GridPosition.x == currentPlayerPos.x && t.GridPosition.y == currentPlayerPos.y), PlayerController.Direction.Left);
                    return;
                }
            }

            if (direction.y > 0.5f)
            {
                if (currentPlayerPos.y - 1 > 0)
                {
                    currentPlayerPos.y--;
                    Player.Move(Map.First(t => t.GridPosition.x == currentPlayerPos.x && t.GridPosition.y == currentPlayerPos.y), PlayerController.Direction.Up);
                    return;
                }
            }

            if (direction.y < -0.5f)
            {
                if (currentPlayerPos.y + 1 <= Map.Last().GridPosition.y)
                {
                    currentPlayerPos.y++;
                    Player.Move(Map.First(t => t.GridPosition.x == currentPlayerPos.x && t.GridPosition.y == currentPlayerPos.y), PlayerController.Direction.Down);
                    return;
                }
            }
        }

        private void Interact()
        {
            if (Player.Player.IsMovingOrInteracting)
            {
                return;
            }

            var currentPlayerPos = Player.Player.GridPosition;
            var currentTile = Map.First(t => t.GridPosition.x == currentPlayerPos.x && t.GridPosition.y == currentPlayerPos.y);

            if (currentTile.Tile.CanDig)
            {
                if (Player.Interact(currentTile))
                {
                    currentTile.Interact(type =>
                    {
                        switch (type)
                        {
                            case ArtifactType.Bone:
                                RewardModalController.ShowModal(currentTile.ArtifactController);
                                break;
                            case ArtifactType.Relic:
                                Player.CollectGems();
                                GemsBalanceController.SetGems(Player.Player.Inventory.GemsBalance);
                                break;
                            default:
                                throw new ArgumentOutOfRangeException(nameof(type), type, null);
                        }
                    });
                }
            }
        }
    }
}