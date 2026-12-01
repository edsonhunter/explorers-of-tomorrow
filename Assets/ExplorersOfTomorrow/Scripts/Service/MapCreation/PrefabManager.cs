using Explores_of_Tomorrow.Controller.MapCreation;
using Explores_of_Tomorrow.Controller.Player;
using UnityEngine;

namespace Explores_of_Tomorrow.Service.MapCreation
{
    public class PrefabManager : MonoBehaviour
    {
        [Header("Prefabs")]
        [SerializeField]
        private BaseTileController baseTile = null;
        public BaseTileController BaseTile => baseTile;
        
        [SerializeField]
        private Sprite _tileNormal = null;
        public Sprite TileNormal => _tileNormal;
        
        [SerializeField]
        private Sprite _tileWall = null;
        public Sprite TileWall => _tileWall;

        [SerializeField]
        private Sprite _tilePrize = null;
        public Sprite TilePrize => _tilePrize;
        
        [SerializeField]
        private Sprite _tileDig = null;
        public Sprite TileDig  => _tileDig ;
        
        [SerializeField]
        private PlayerController playerControllerPrefab= null;
        public PlayerController PlayerControllerPrefab => playerControllerPrefab;
        
    }
}