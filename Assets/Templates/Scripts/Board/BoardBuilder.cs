using UnityEngine;
using UnityEngine.Rendering;
using Zenject;

namespace CrazyPawn
{
    public class BoardBuilder : IInitializable
    {
        private readonly IBoard _board;
        private readonly CrazyPawnSettings _settings;
        private readonly CrazyPawnExtraSettings _extraSettings;

        public BoardBuilder(IBoard board, CrazyPawnSettings settings, CrazyPawnExtraSettings extraSettings)
        {
            _board = board;
            _settings = settings;
            _extraSettings = extraSettings;
        }

        public void Initialize()
        {
            var side = _board.HalfExtent * 2f;

            var board = new GameObject("Board");
            board.transform.position = Vector3.zero;

            var filter = board.AddComponent<MeshFilter>();
            filter.sharedMesh = CreateQuad(side);

            var renderer = board.AddComponent<MeshRenderer>();
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            renderer.sharedMaterial = CreateMaterial(CreateTexture());
        }

        private Mesh CreateQuad(float side)
        {
            var half = side * 0.5f;

            return new Mesh
            {
                vertices = new[]
                {
                    new Vector3(-half, 0f, -half),
                    new Vector3(-half, 0f, half),
                    new Vector3(half, 0f, half),
                    new Vector3(half, 0f, -half)
                },
                uv = new[]
                {
                    new Vector2(0f, 0f),
                    new Vector2(0f, 1f),
                    new Vector2(1f, 1f),
                    new Vector2(1f, 0f)
                },
                normals = new[] { Vector3.up, Vector3.up, Vector3.up, Vector3.up },
                triangles = new[] { 0, 1, 2, 0, 2, 3 }
            };
        }

        private Texture2D CreateTexture()
        {
            var size = _settings.CheckerboardSize;

            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp
            };

            for (var y = 0; y < size; y++)
            {
                for (var x = 0; x < size; x++)
                {
                    var isWhite = ((x + y) & 1) == 0;
                    texture.SetPixel(x, y, isWhite ? _settings.WhiteCellColor : _settings.BlackCellColor);
                }
            }

            texture.Apply();
            return texture;
        }

        private Material CreateMaterial(Texture2D texture)
        {
            var material = new Material(_extraSettings.BoardMaterial);
            material.mainTexture = texture;
            material.SetFloat("_Cull", (float)CullMode.Off);
            return material;
        }
    }
}
