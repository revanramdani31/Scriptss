// Scripts/GlobalState.cs
using Godot;
using System;
using System.Collections.Generic;

// Kita tidak perlu mewarisi dari Node karena ini hanya untuk menyimpan data
public static class GlobalState
{
	// Jadikan list ini 'static' agar bisa diakses dari mana saja tanpa perlu instance
	public static List<InteractiveShape> Shapes = new List<InteractiveShape>();
}
