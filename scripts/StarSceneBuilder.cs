using Godot;
using System;
using System.Collections.Generic;
using System.Globalization;


namespace editor_tools{
	
	
	[Tool]
	[GlobalClass]
	public partial class StarSceneBuilder : EditorScript{
		public string TxtPath = "res://angel.txt";
		string OutputScenePath = "res://angel.tscn";
		
		private const string MaterialPath = "res://star_material.tres";
		public float QuadSize = 0.5f;

		
		public override void _Run(){
			var points = LoadPoints(TxtPath);
			
			var mat = ResourceLoader.Load<Material>(MaterialPath);
			if (mat == null){
				GD.PushError($"Failed to load material: {MaterialPath}");
				return;
			}
			
			var quad = new QuadMesh {
				Size = new Vector2(QuadSize, QuadSize),
				Material = mat
			};
			
			var multiMesh = new MultiMesh {
				TransformFormat = MultiMesh.TransformFormatEnum.Transform3D,
				Mesh = quad,
				InstanceCount = points.Count
			};
			
			for (int i = 0; i < points.Count; i++){
				multiMesh.SetInstanceTransform(i, new Transform3D(Basis.Identity, points[i]));
			}
			
			var root = new Node3D { Name = "StarRoot" };
			var mmInstance = new MultiMeshInstance3D {
				Name = "StarMultiMesh",
				Multimesh = multiMesh
			};
			
			root.AddChild(mmInstance);
			mmInstance.Owner = root;
			
			//Lights
			var rng = new RandomNumberGenerator();
			rng.Seed = 42;
			
			for (int i = 0; i < points.Count; i++){
				if (rng.Randf() < 0.02f){
					GD.Print(points[i]);
					var light = new OmniLight3D {
						Name = $"StarLight_{i}",
						Position = points[i],
						LightEnergy = 1.5f,
						LightColor = new Color(0.75f, 0.35f, 1.0f),
						OmniRange = 16.0f,
						ShadowEnabled = false
					};
					root.AddChild(light);
					light.Owner = root;
				}
			}
			
			
			//Create scene
			var packed = new PackedScene();
			var packErr = packed.Pack(root);
			
			if (packErr != Error.Ok){
				GD.PushError($"Failed to pack scene: {packErr}");
				return;
			}
			
			var saveErr = ResourceSaver.Save(packed, OutputScenePath);
			GD.Print(saveErr == Error.Ok
				? $"Saved {points.Count} billboarded stars to {OutputScenePath}"
				: $"Failed to save scene: {saveErr}");
		}

		private List<Vector3> LoadPoints(string path){
			var result = new List<Vector3>();
			if (!FileAccess.FileExists(path)){
				GD.PushError($"File not found: {path}");
				return result;
			}
		
			using var file = FileAccess.Open(path, FileAccess.ModeFlags.Read);
			while (!file.EofReached()){
				string line = file.GetLine().Trim();
				if (string.IsNullOrEmpty(line))
					continue;
		
				string[] parts = line.Split(',');
				if (parts.Length >= 3 &&
				    float.TryParse(parts[0].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out float x) &&
				    float.TryParse(parts[1].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out float y) &&
				    float.TryParse(parts[2].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out float z)){
					result.Add(new Vector3(x, y, z));
				}
			}
		
			return result;
		}
	}
}