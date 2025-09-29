// Karya1.cs (Versi Interaktif)
using Godot;
using System;
using System.Collections.Generic;

public partial class Karya1 : Node2D
{
	private List<InteractiveShape> _shapes = new List<InteractiveShape>();
	private InteractiveShape _selectedShape = null;

	private Vector2 _dragStartMousePos;
	private Vector2 _dragStartShapePos;

	public override void _Ready()
	{
		ScreenUtils.Initialize(GetViewport()); // Initialize ScreenUtils

		// Hapus bentuk-bentuk statis dan ganti dengan objek interaktif
		// Contoh 1: Persegi
		var persegiPoints = new List<Vector2>
		{
			new Vector2(100, 100),
			new Vector2(150, 100),
			new Vector2(150, 150),
			new Vector2(100, 150)
		};
		_shapes.Add(new InteractiveShape(persegiPoints, ColorUtils.ColorStorage(4))); // Kuning

		// Contoh 2: Persegi Panjang
		var persegiPanjangPoints = new List<Vector2>
		{
			new Vector2(200, 150),
			new Vector2(280, 150),
			new Vector2(280, 190),
			new Vector2(200, 190)
		};
		_shapes.Add(new InteractiveShape(persegiPanjangPoints, ColorUtils.ColorStorage(3))); // Biru

		// Tambahkan tombol kembali
		var backButton = new Button();
		backButton.Text = "Back";
		backButton.Position = new Vector2(10, 10);
		AddChild(backButton);
		backButton.Pressed += OnBackButtonPressed;
	}

	private void OnBackButtonPressed()
	{
		GetTree().ChangeSceneToFile("res://Scenes/Welcome.tscn");
	}

	public override void _Draw()
	{
		// Gambar batas margin
		var margin = new BentukDasar().Margin();
		GraphicsUtils.PutPixelAll(this, margin, GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(6));

		// Gambar setiap bentuk
		foreach (var shape in _shapes)
		{
			shape.Draw(this);
		}
	}

	public override void _Process(double delta)
	{
		// Panggil QueueRedraw agar _Draw() dieksekusi setiap frame untuk update visual
		QueueRedraw();

		// Cek input keyboard untuk transformasi jika ada bentuk yang dipilih
		if (_selectedShape != null)
		{
			HandleTransformationInput(delta);
		}
	}

	private void HandleTransformationInput(double delta)
	{
		float rotationSpeed = Mathf.Pi; // Radian per detik (180 derajat/detik)
		float scaleSpeed = 0.5f;

		// Rotasi dengan panah kiri/kanan
		if (Input.IsActionPressed("ui_left"))
			_selectedShape.RotationRadian -= rotationSpeed * (float)delta;
		if (Input.IsActionPressed("ui_right"))
			_selectedShape.RotationRadian += rotationSpeed * (float)delta;

		// Skala dengan tombol plus/minus
		if (Input.IsKeyPressed(Key.Plus) || Input.IsKeyPressed(Key.Equal))
			_selectedShape.Scale += new Vector2(scaleSpeed, scaleSpeed) * (float)delta;
		if (Input.IsKeyPressed(Key.Minus))
			_selectedShape.Scale -= new Vector2(scaleSpeed, scaleSpeed) * (float)delta;
	}

	public override void _Input(InputEvent @event)
	{
		// Logika untuk seleksi dan drag-and-drop
		if (@event is InputEventMouseButton mouseButton)
		{
			if (mouseButton.ButtonIndex == MouseButton.Left)
			{
				if (mouseButton.Pressed)
				{
					HandleMouseClick(mouseButton.Position);
				}
				else
				{
					// Lepas drag
					if (_selectedShape != null) _selectedShape.IsDragging = false;
				}
			}
		}
		else if (@event is InputEventMouseMotion mouseMotion)
		{
			if (_selectedShape != null && _selectedShape.IsDragging)
			{
				Vector2 mouseDelta = mouseMotion.Position - _dragStartMousePos;
				_selectedShape.Position = _dragStartShapePos + mouseDelta;
			}
		}
	}

	private void HandleMouseClick(Vector2 clickPosition)
	{
		bool aShapeWasClicked = false;
		// Iterasi dari atas ke bawah (bentuk yang terakhir digambar dicek duluan)
		for (int i = _shapes.Count - 1; i >= 0; i--)
		{
			var shape = _shapes[i];
			if (!aShapeWasClicked && shape.BoundingBox.HasPoint(clickPosition))
			{
				// Jika bentuk ini diklik, jadikan sebagai _selectedShape
				_selectedShape = shape;
				_selectedShape.IsSelected = true;
				_selectedShape.IsDragging = true;
				
				// Simpan posisi awal untuk drag
				_dragStartMousePos = clickPosition;
				_dragStartShapePos = _selectedShape.Position;
				
				aShapeWasClicked = true;
			}
			else
			{
				// Batalkan seleksi bentuk lain
				shape.IsSelected = false;
			}
		}

		// Jika klik di area kosong, batalkan semua seleksi
		if (!aShapeWasClicked)
		{
			_selectedShape = null;
		}
	}
}
