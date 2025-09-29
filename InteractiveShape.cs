// InteractiveShape.cs
using Godot;
using System.Collections.Generic;
using System.Linq; // Dibutuhkan untuk .Min() dan .Max()

public class InteractiveShape
{
	// Properti dasar bentuk
	public List<Vector2> BasePoints { get; private set; }
	public Vector2 Position { get; set; }
	public float RotationRadian { get; set; }
	public Vector2 Scale { get; set; }
	public Color Color { get; set; }

	// Properti status interaksi
	public bool IsSelected { get; set; } = false;
	public bool IsDragging { get; set; } = false;

	// Bounding box untuk deteksi klik
	public Rect2 BoundingBox { get; private set; }

	private BentukDasar _bentukDasar = new BentukDasar();
	private TransformasiFast _transformasi = new TransformasiFast();

	public InteractiveShape(List<Vector2> points, Color color)
	{
		BasePoints = points;
		Color = color;

		// Inisialisasi posisi, skala, dan rotasi awal
		Position = CalculateCenter(points); // Atur posisi awal ke pusat bentuk
		Scale = Vector2.One;
		RotationRadian = 0f;

		// Pindahkan BasePoints agar berpusat di (0,0) untuk transformasi yang benar
		for (int i = 0; i < BasePoints.Count; i++)
		{
			BasePoints[i] -= Position;
		}

		UpdateBoundingBox(GetTransformedPoints());
	}

	// Fungsi untuk menggambar bentuk ke layar
	public void Draw(Node2D node)
	{
		var transformedPoints = GetTransformedPoints();
		var polygonPoints = _bentukDasar.Polygon(transformedPoints);
		GraphicsUtils.PutPixelAll(node, polygonPoints, color: Color);
		UpdateBoundingBox(transformedPoints);

		// Jika terpilih, gambar kotak seleksi di sekelilingnya
		if (IsSelected)
		{
			node.DrawRect(BoundingBox, Colors.Yellow, false, 2.0f);
		}
	}

	// Menghitung titik-titik setelah ditransformasi
	public List<Vector2> GetTransformedPoints()
	{
		var matrix = System.Numerics.Matrix4x4.Identity;

		// Urutan transformasi: Skala -> Rotasi -> Translasi
		// (Kita tidak butuh pivot karena BasePoints sudah berpusat di 0,0)
		_transformasi.Scaling(ref matrix, Scale.X, Scale.Y, Vector2.Zero);
		_transformasi.RotationClockwise(ref matrix, RotationRadian, Vector2.Zero);
		_transformasi.Translation(ref matrix, Position.X, Position.Y);

		return _transformasi.GetTransformPoint(matrix, BasePoints);
	}

	// Memperbarui bounding box
	private void UpdateBoundingBox(List<Vector2> transformedPoints)
	{
		if (transformedPoints == null || !transformedPoints.Any())
		{
			BoundingBox = new Rect2();
			return;
		}

		float minX = transformedPoints.Min(p => p.X);
		float minY = transformedPoints.Min(p => p.Y);
		float maxX = transformedPoints.Max(p => p.X);
		float maxY = transformedPoints.Max(p => p.Y);

		BoundingBox = new Rect2(new Vector2(minX, minY), new Vector2(maxX - minX, maxY - minY));
	}

	// Menghitung titik tengah dari sekumpulan titik
	private static Vector2 CalculateCenter(List<Vector2> points)
	{
		if (points == null || !points.Any()) return Vector2.Zero;
		float sumX = 0;
		float sumY = 0;
		foreach (var p in points)
		{
			sumX += p.X;
			sumY += p.Y;
		}
		return new Vector2(sumX / points.Count, sumY / points.Count);
	}
}
