using System.Collections;
using RimWorld.Planet;
using UnityEngine;
using Verse;

namespace SmurphWorldMapSearch;

public class WorldDrawLayerHighlight : WorldDrawLayer
{
	private static WorldDrawLayerHighlight? _instance;

	private const int MaxVerticesPerMesh = 40000;

	private readonly List<Vector3> _tmpPoints = new List<Vector3>();

	private readonly List<int> _tmpTris = new List<int>();

	private readonly List<PlanetTile> _added = new List<PlanetTile>();

	private bool[]? _tilesLit;

	private Material? _material;

	public override bool ShouldRegenerate => false;

	public WorldDrawLayerHighlight()
	{
		_instance = this;
	}

	public static void Clear()
	{
		_instance?.DoClear();
	}

	public static void Add(PlanetTile tile)
	{
		_instance?.DoAdd(tile);
	}

	private void DoClear()
	{
		subMeshes.Clear();
		_added.Clear();
		_tilesLit ??= MakeTilesLit();
		for (int i = 0; i < _tilesLit.Length; i++)
		{
			_tilesLit[i] = false;
		}
	}

	private void DoAdd(PlanetTile tile)
	{
		int tileId = tile.tileId;
		_tilesLit ??= MakeTilesLit();
		if (!_tilesLit[tileId])
		{
			_tilesLit[tileId] = true;
			_added.Add(tile);
		}
	}

	public override IEnumerable Regenerate()
	{
		yield break;
	}

	public override void Render()
	{
		if (Visible)
		{
			Update();
			base.Render();
		}
	}

	private void Update()
	{
		if (_added.Count == 0)
		{
			return;
		}
		_tilesLit ??= MakeTilesLit();
		_material ??= MaterialPool.MatFrom("anonymous.SmurphWorldMapSearch/Highlight", ShaderDatabase.WorldOverlayAdditive, new Color(0f, 1f, 1f, 0.35f), 3560);
		LayerSubMesh layerSubMesh = GetRefreshedSubMesh();
		foreach (PlanetTile planetTile in _added)
		{
			if (layerSubMesh.verts.Count > MaxVerticesPerMesh)
			{
				layerSubMesh.FinalizeMesh(MeshParts.All);
				layerSubMesh = GetSubMesh(_material);
			}
			AddTile(planetTile, layerSubMesh);
		}
		layerSubMesh.FinalizeMesh(MeshParts.All);
		_added.Clear();
	}

	private LayerSubMesh GetRefreshedSubMesh()
	{
		LayerSubMesh layerSubMesh = GetSubMesh(_material);
		if (layerSubMesh.finalized)
		{
			_tmpPoints.Clear();
			_tmpPoints.AddRange(layerSubMesh.verts);
			int count = _tmpPoints.Count;
			_tmpPoints.AddRange(layerSubMesh.uvs);
			_tmpTris.Clear();
			_tmpTris.AddRange(layerSubMesh.tris);
			layerSubMesh.Clear(MeshParts.All);
			for (int i = 0; i < count; i++)
			{
				layerSubMesh.verts.Add(_tmpPoints[i]);
			}
			for (int j = count; j < _tmpPoints.Count; j++)
			{
				layerSubMesh.uvs.Add(_tmpPoints[j]);
			}
			layerSubMesh.tris.AddRange(_tmpTris);
		}
		return layerSubMesh;
	}

	private void AddTile(PlanetTile tile, LayerSubMesh layerSubMesh)
	{
		Find.WorldGrid.GetTileVertices(tile, _tmpPoints);
		int count = _tmpPoints.Count;
		int count2 = layerSubMesh.verts.Count;
		for (int i = 0; i < count; i++)
		{
			layerSubMesh.verts.Add(_tmpPoints[i] + _tmpPoints[i].normalized * 0.018f);
			layerSubMesh.uvs.Add((GenGeo.RegularPolygonVertexPosition(count, i) + Vector2.one) / 2f);
			if (i < count - 2)
			{
				layerSubMesh.tris.Add(count2 + i + 2);
				layerSubMesh.tris.Add(count2 + i + 1);
				layerSubMesh.tris.Add(count2);
			}
		}
	}

	private bool[] MakeTilesLit()
	{
		return new bool[Find.World.grid.Surface.TilesCount];
	}
}
