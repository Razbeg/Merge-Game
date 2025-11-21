using System.Collections;
using TMPro;
using UnityEngine;

namespace MiniIT.MERGE
{
    public class MergeItem : MonoBehaviour, IMergeItem
    {
        [Header("View")]
        [SerializeField]
        private SpriteRenderer spriteRenderer = null;

        [SerializeField]
        private TextMeshPro textMesh = null;

        [Header("Animation")]
        [SerializeField]
        private float spawnAnimationDuration = 0.2f;

        [SerializeField]
        private float mergeAnimationDuration = 0.15f;

        [SerializeField]
        private float mergeScaleMultiplier = 1.2f;

        private MergeItemSettings settings = null;
        private Vector3 defaultScale;

        #region IMergeItem

        public int Level { get; private set; }

        public GridPosition Position { get; private set; }

        public event System.Action<IMergeItem> LevelChanged;

        public void Init(GridPosition position, int level)
        {
            Init(position, level, null);
        }

        public void SetPosition(GridPosition position)
        {
            Position = position;
            transform.position = position.ToWorld(transform.position.y);
        }

        public void Upgrade()
        {
            Level++;
            ApplyVisual();

            if (LevelChanged != null)
            {
                LevelChanged(this);
            }
        }

        #endregion

        public MergeItemSettings Settings
        {
            get { return settings; }
        }

        public void Init(GridPosition position, int level, MergeItemSettings itemSettings)
        {
            settings = itemSettings;
            Position = position;
            Level = level;

            ApplyVisual();
            transform.position = position.ToWorld();
            PlaySpawnAnimation();
        }

        public void SetDragWorldPosition(Vector3 worldPosition)
        {
            transform.position = new Vector3(worldPosition.x, transform.position.y, worldPosition.z);
        }

        public void SnapToGridPosition()
        {
            transform.position = Position.ToWorld(transform.position.y);
        }

        public void PlaySpawnAnimation()
        {
            StopAllCoroutines();
            StartCoroutine(SpawnAnimationCoroutine());
        }

        public void PlayMergeAnimationAndDestroy()
        {
            StopAllCoroutines();
            StartCoroutine(MergeAnimationCoroutine());
        }

        private void Awake()
        {
            if (spriteRenderer == null)
            {
                spriteRenderer = GetComponent<SpriteRenderer>();
            }

            defaultScale = transform.localScale;
        }

        private void ApplyVisual()
        {
            if (settings == null)
            {
                return;
            }

            MergeItemSettings.LevelData levelData = settings.GetByLevel(Level);
            if (levelData == null)
            {
                return;
            }

            if (spriteRenderer != null)
            {
                spriteRenderer.sprite = levelData.Icon;
            }

            if (textMesh != null)
            {
                textMesh.text = Level.ToString();
            }
        }

        private IEnumerator SpawnAnimationCoroutine()
        {
            float elapsed = 0.0f;
            transform.localScale = Vector3.zero;

            while (elapsed < spawnAnimationDuration)
            {
                elapsed += Time.deltaTime;

                float progress = 0.0f;
                if (spawnAnimationDuration > 0.0f)
                {
                    progress = Mathf.Clamp01(elapsed / spawnAnimationDuration);
                }

                transform.localScale = Vector3.Lerp(Vector3.zero, defaultScale, progress);
                yield return null;
            }

            transform.localScale = defaultScale;
        }

        private IEnumerator MergeAnimationCoroutine()
        {
            float elapsed = 0.0f;
            float halfDuration = mergeAnimationDuration * 0.5f;

            Vector3 startScale = defaultScale;
            Vector3 targetScale = defaultScale * mergeScaleMultiplier;

            while (elapsed < halfDuration)
            {
                elapsed += Time.deltaTime;

                if (elapsed <= halfDuration)
                {
                    float forwardProgress = 0.0f;
                    if (halfDuration > 0.0f)
                    {
                        forwardProgress = Mathf.Clamp01(elapsed / halfDuration);
                    }

                    transform.localScale = Vector3.Lerp(startScale, targetScale, forwardProgress);
                }
                else
                {
                    float backwardElapsed = elapsed - halfDuration;
                    float backwardProgress = 0.0f;
                    if (halfDuration > 0.0f)
                    {
                        backwardProgress = Mathf.Clamp01(backwardElapsed / halfDuration);
                    }

                    transform.localScale = Vector3.Lerp(targetScale, Vector3.zero, backwardProgress);
                }

                yield return null;
            }

            transform.localScale = Vector3.zero;
            Destroy(gameObject);
        }
    }
}