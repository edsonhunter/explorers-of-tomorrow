using System;
using DG.Tweening;
using Explores_of_Tomorrow.Controller.Board;
using Explores_of_Tomorrow.Domain.Interfaces;
using Explores_of_Tomorrow.Utils;
using UnityEngine;
using Random = System.Random;

namespace Explores_of_Tomorrow.Controller.Player
{
    [Serializable]
    public class CharacterSprite
    {
        public Sprite up;
        public Sprite down;
        public Sprite left;
        public Sprite right;
    }

    public class PlayerController : MonoBehaviour
    {
        public enum Direction
        {
            Up,
            Down,
            Left,
            Right
        }

        [SerializeField]
        private SpriteRenderer _renderer;
        private SpriteRenderer Renderer => _renderer;

        [SerializeField]
        private CharacterSprite _sprites;
        private CharacterSprite Sprites => _sprites;

        [SerializeField]
        private TileZOrder _playerZOrder;
        private TileZOrder PlayerZOrder => _playerZOrder;

        [SerializeField]
        private TileZOrder _shadowZOrder;
        private TileZOrder ShadowZOrder => _shadowZOrder;

        [SerializeField]
        private ParticleSystem _digParticle;
        private ParticleSystem  DigParticle => _digParticle;

        private Direction PlayerDirection { get; set; }
        public IPlayer Player { get; set; }

        [Header("Debug")]
        public Vector2 GridPosition = Vector2.zero;

        public void Init(IPlayer player, TileController tileController)
        {
            Player = player;
            Player.SetPosition(tileController.GridPosition);
            transform.position = tileController.transform.position;
            UpdateZOrder();
            GridPosition = Player.GridPosition;
            Camera.main.transform.SetParent(transform);
            Camera.main.transform.localPosition = 10 * Vector3.back;
        }

        public void Move(TileController tile, Direction direction)
        {
            if (tile.Tile.Impassible)
            {
                return;
            }
            SetPlayerSprite(direction);
            Player.Move(tile.GridPosition);
            Vector3 pos = tile.transform.position;
            Sequence movingSequence = DOTween.Sequence();
            movingSequence.Append(transform.DOMove(pos, 0.5f).SetEase(Ease.Linear));
            movingSequence.OnComplete(() =>
            {
                Player.FinishJob();
                UpdateZOrder();
            });
        }

        public bool Interact(TileController tile)
        {
            DigParticle.Play();
            Sequence diggingSequence = DOTween.Sequence();
            diggingSequence.Append(transform.DOPunchScale(0.2f * Vector3.one, 0.5f, 0));
            diggingSequence.AppendInterval(0.5f);
            diggingSequence.OnComplete(() => { Player.FinishJob(); });

            if (!tile.Tile.HasArtifact)
            {
                Debug.Log("*Puf* No more artifact");
                return false;
            }
            
            Player.Dig();
            tile.Tile.Dig();
            return true;
        }

        public void CollectGems()
        {
            var randomGemAmount = new Random().Next(100);
            Player.AddGems(randomGemAmount);
        }

        private void SetPlayerSprite(Direction direction)
        {
            PlayerDirection = direction;
            switch (PlayerDirection)
            {
                case Direction.Up:
                    Renderer.sprite = Sprites.up;
                    break;
                case Direction.Down:
                    Renderer.sprite = Sprites.down;
                    break;
                case Direction.Left:
                    Renderer.sprite = Sprites.left;
                    break;
                case Direction.Right:
                    Renderer.sprite = Sprites.right;
                    break;
            }
        }

        private void UpdateZOrder()
        {
            PlayerZOrder.UpdateZOrder();
            ShadowZOrder.UpdateZOrder();
        }
    }
}