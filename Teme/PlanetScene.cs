using OpenTK.Mathematics;
using OpenTK.Windowing.GraphicsLibraryFramework;

namespace Egc;

public sealed class PlanetScene : Scene
{
    private const string NewPlanet = "genereaza planeta noua";
    private const string ToggleClouds = "nori porniti / opriti";

    private Material _planetMat = null!;
    private Material _atmosMat = null!;
    private SceneObject _planetObj = null!;
    private SceneObject _atmosObj = null!;

    private Tween _seedTween = null!;
    private Tween _cloudTween = null!;
    private bool _cloudsVisible = true;
    private readonly Random _random = new();

    private static readonly Vector3 WorldSunDir = new Vector3(-0.6f, 0.5f, 0.8f).Normalized();

    public override string Name => "planeta";

    public override IEnumerable<string> ActionNames => new[] { NewPlanet, ToggleClouds };

    public override string Status =>
        $"nori: {(_cloudsVisible ? "da" : "nu")} | nivel mare: {_planetMat.Uniforms.Get<float>("uSeaLevel"):0.00}";

    protected override void Load(Input input)
    {
        CameraPosition = new Vector3(0.0f, 0.4f, 4.2f);
        CameraTarget = Vector3.Zero;

        input.Bind(NewPlanet, Keys.G);
        input.Bind(ToggleClouds, Keys.Space);

        Mesh sphere = AddMesh(Shapes.ShadedSphere(1.0f, 64, 32));

        _planetMat = AddMaterial("planeta", "procedural.vert", "planet.frag")
            .Param("uSeaLevel", 0.25f, 0.65f, 0.46f)
            .Param("uNoiseScale", 1.0f, 6.0f, 2.4f)
            .Param("uIceLat", 0.40f, 1.00f, 0.76f)
            .Param("uCloudDensity", 0.20f, 0.85f, 0.52f)
            .Param("uCloudSpeed", 0.0f, 0.5f, 0.08f);

        Vector3 initialSeed = new(1.2f, 3.4f, 5.6f);
        _seedTween = new Tween(initialSeed, initialSeed, 1.2f, Easing.EaseInOut);
        _cloudTween = Tween.Float(1.0f, 1.0f, 0.6f, Easing.EaseInOut);

        _planetMat.Uniforms.Set("uSeed", initialSeed);
        _planetMat.Uniforms.Set("uCloudOpacity", 1.0f);
        _planetMat.Uniforms.Set("uSunDir", WorldSunDir);

        _atmosMat = AddMaterial("atmosfera", "procedural.vert", "atmosphere.frag")
            .Param("uAtmosIntensity", 0.0f, 1.5f, 0.85f);
        _atmosMat.Transparent = true;
        _atmosMat.Uniforms.Set("uAtmosColor", new Vector3(0.35f, 0.65f, 1.0f));
        _atmosMat.Uniforms.Set("uSunDir", WorldSunDir);
        _atmosMat.Uniforms.Set("uCameraLocalPos", CameraPosition);

        _planetObj = AddObject("planeta", sphere, _planetMat);
        _planetObj.Spin = new Vector3(0.0f, 6.0f, 0.0f);

        _atmosObj = AddObject("atmosfera", sphere, _atmosMat);
        _atmosObj.Transform.Scale = new Vector3(1.06f);
    }

    public override void Update(float dt, Input input)
    {
        if (input.WasPressed(NewPlanet))
        {
            Vector3 nextSeed = new(
                (float)_random.NextDouble() * 40.0f - 20.0f,
                (float)_random.NextDouble() * 40.0f - 20.0f,
                (float)_random.NextDouble() * 40.0f - 20.0f);
            _seedTween.GoTo(nextSeed, 1.2f);
        }

        if (input.WasPressed(ToggleClouds))
        {
            _cloudsVisible = !_cloudsVisible;
            _cloudTween.GoTo(_cloudsVisible ? 1.0f : 0.0f, 0.6f);
        }

        _seedTween.Update(dt);
        _cloudTween.Update(dt);

        base.Update(dt, input);

        Quaternion invPlanetRot = Quaternion.FromAxisAngle(Vector3.UnitY, MathHelper.DegreesToRadians(-_planetObj.Transform.Rotation.Y));
        _planetMat.Uniforms.Set("uSeed", _seedTween.Value);
        _planetMat.Uniforms.Set("uCloudOpacity", _cloudTween.Scalar);
        _planetMat.Uniforms.Set("uSunDir", Vector3.Transform(WorldSunDir, invPlanetRot));

        _atmosMat.Uniforms.Set("uSunDir", WorldSunDir);
        _atmosMat.Uniforms.Set("uCameraLocalPos", CameraPosition / _atmosObj.Transform.Scale.X);
    }

    public override IEnumerable<string> Describe()
    {
        foreach (string line in base.Describe()) yield return line;
        yield return $"zgomot seed : {UniformSet.Format(_seedTween.Value)}";
        yield return $"Nori           : {(_cloudsVisible ? "vizibili" : "ascunsi")} (opacitate {_cloudTween.Scalar:0.00})";
        yield return $"Nivel mare     : {_planetMat.Uniforms.Get<float>("uSeaLevel"):0.###}";
        yield return $"Latitudine gheata: {_planetMat.Uniforms.Get<float>("uIceLat"):0.###}";
    }
}
