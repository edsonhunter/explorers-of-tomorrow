using System;
using UnityEngine;
using System.Linq;
using System.Collections.Generic;
using Explores_of_Tomorrow.Controller.MapCreation;
using Explores_of_Tomorrow.Controller.Player;
using Explores_of_Tomorrow.Domain.Interfaces;
using Explores_of_Tomorrow.Utils;
using UnityEngine.SceneManagement;

namespace Explores_of_Tomorrow.Service.MapCreation
{
    public class MapCreator : MonoBehaviour
    {
        [SerializeField]
        private Vector2 mapSize = new Vector2(5, 10);
        
        [SerializeField]
        private Transform _mapTransform = null;
        private Transform mapTransform => _mapTransform;

        [SerializeField]
        private PrefabManager _prefabManager = null;
        public PrefabManager PrefabManager => _prefabManager;

        [SerializeField]
        private string _mapName = null;
        public string MapName => _mapName;

        private PlayerController Player { get; set; }
        
        private List<BaseTileController> map { get; set; }

        public TileType palletSelection = TileType.Normal;

        private void Start()
        {
            GenerateBlankMap();
        }

        private void GenerateBlankMap()
        {
            //initializing cleaning container
            for (int i = 0; i < mapTransform.childCount; i++)
            {
                Destroy(mapTransform.GetChild(i).gameObject);
            }

            map = new List<BaseTileController>();
            var prefab = PrefabManager.BaseTile;
            for (int i = 0; i < mapSize.x; i++)
            {
                for (int j = 0; j < mapSize.y; j++)
                {
                    BaseTileController baseTile = Instantiate(prefab, new Vector3(i - Mathf.Floor(mapSize.x / 2), -j + Mathf.Floor(mapSize.y / 2), 0),
                        Quaternion.Euler(new Vector3()), mapTransform);
                    baseTile.Init(i, j, TileType.Normal, this);
                    map.Add(baseTile);
                }
            }
        }

        private void LoadMapFromXML()
        {
            //initializing cleaning container
            for (int i = 0; i < mapTransform.childCount; i++)
            {
                Destroy(mapTransform.GetChild(i).gameObject);
            }

            MapJsonContainer container = SerializationUtil.Load<MapJsonContainer>("map");

            mapSize = new Vector2(container.sizeX, container.sizeY);

            map = new List<BaseTileController>();
            var prefab = PrefabManager.BaseTile;
            for (int i = 0; i < mapSize.x; i++)
            {
                for (int j = 0; j < mapSize.y; j++)
                {
                    BaseTileController baseTile = Instantiate(prefab, new Vector3(i - Mathf.Floor(mapSize.x / 2), -j + Mathf.Floor(mapSize.y / 2), 0), 
                        Quaternion.Euler(new Vector3()), mapTransform);
                    baseTile.Init(i, j, (TileType) container.tiles.First(x => x.locX == i && x.locY == j).id, this);
                    map.Add(baseTile);
                }
            }
        }

        private void SaveMapToXML()
        {
            SerializationUtil.Save("map", MapSaveLoad.CreateMapContainer(map));
        }

        private void OnGUI()
        {
            if (GUI.Button(new Rect(10, Screen.height - 80, 90, 40), "Normal"))
            {
                palletSelection = TileType.Normal;
            }
            
            if (GUI.Button(new Rect(10 + (100 + 10) * 1, Screen.height - 80, 90, 40), "Wall"))
            {
                palletSelection = TileType.Wall;
            }
            
            if (GUI.Button(new Rect(10, Screen.height - 40, 90, 40), "Dig"))
            {
                palletSelection = TileType.Dig;
            }

            if (GUI.Button(new Rect(10 + (100 + 10) * 1, Screen.height - 40, 90, 40), "Prize"))
            {
                palletSelection = TileType.Prize;
            }
            
            if (GUI.Button( new Rect(Screen.width - (100 + 10) * 3, Screen.height - 80, 90, 40), "Clear"))
            {
                GenerateBlankMap();
            }

            if (GUI.Button(new Rect(Screen.width - (100 + 10) * 2, Screen.height - 80, 90, 40), "Load"))
            {
                LoadMapFromXML();
            }
            
            if (GUI.Button(new Rect(Screen.width - (100 + 10) * 1, Screen.height - 80, 90, 40), "Save"))
            {
                SaveMapToXML();
            }
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                SceneManager.LoadScene("MapSelection");
            }
        }
    }
}