using OpenTK.Mathematics;
using OpenTK.Windowing.GraphicsLibraryFramework;

namespace Egc;

public sealed class NightScene : Scene
{
    private const string ToggleLamps = "felinarele: aprindere / stingere pe rand";
    private const string ToggleFlashlight = "lanterna: pornita / oprita";
    private const int LampCount = 4;

    private static readonly Vector3[] LampPositions =
    {
        new(-3.8f, 2.45f, -2.5f),
        new(3.8f, 2.45f, -2.5f),
        new(-4.2f, 2.45f, 2.8f),
        new(4.2f, 2.45f, 2.8f),
    };

    private Material _night = null!;
    private readonly SceneObject[] _bulbs = new SceneObject[LampCount];
    private readonly Tween[] _lampTweens = new Tween[LampCount];
    private readonly float[] _lampDelays = new float[LampCount];
    private bool _lampsOn = true;

    private Tween _spotTween = Tween.Float(1.1f, 1.1f, 0.35f, Easing.EaseInOut);
    private bool _flashlightOn = true;
    private float _savedSpotPower = 1.1f;
    private float _time;

    public override string Name => "noaptea";

    public override IEnumerable<string> ActionNames => new[] { ToggleLamps, ToggleFlashlight };

    public override string Status
    {
        get
        {
            int activeLamps = 0;
            for (int i = 0; i < LampCount; i++)
            {
                if (_lampTweens[i].Scalar > 0.1f) activeLamps++;
            }
            return $"felinare: {activeLamps}/{LampCount} | lanterna: {(_flashlightOn ? "pornita" : "oprita")}";
        }
    }

    protected override void Load(Input input)
    {
        CameraPosition = new Vector3(0.0f, 4.5f, 10.5f);
        CameraTarget = new Vector3(0.0f, 1.4f, 0.0f);

        input.Bind(ToggleLamps, Keys.Space);
        input.Bind(ToggleFlashlight, Keys.Z);

        _night = AddMaterial("noapte", "phong.vert", "night.frag")
            .Param("uMoonStrength", 0.0f, 1.5f, 0.35f)
            .Param("uSpotPower", 0.0f, 2.5f, 1.1f)
            .Param("uSpotAngle", 5.0f, 45.0f, 18.0f)
            .Param("uKs", 0.0f, 1.5f, 0.45f)
            .Param("uShininess", 1.0f, 256.0f, 32.0f);

        _night.Uniforms.Set("uAmbient", new Vector3(0.03f, 0.04f, 0.07f));
        _night.Uniforms.Set("uMoonDir", Vector3.Normalize(new Vector3(-0.4f, -1.0f, -0.3f)));
        _night.Uniforms.Set("uMoonColor", new Vector3(0.55f, 0.68f, 1.0f));
        _night.Uniforms.Set("uLampColor", new Vector3(1.0f, 0.78f, 0.42f));

        for (int i = 0; i < LampCount; i++)
        {
            _lampTweens[i] = Tween.Float(1.0f, 1.0f, 0.6f, Easing.EaseInOut);
            _night.Uniforms.Set($"uLampPos[{i}]", LampPositions[i]);
            _night.Uniforms.Set($"uLampPower[{i}]", 1.0f);
        }

        Mesh floor = AddMesh(Shapes.Quad(28.0f, 24.0f));
        Mesh cube = AddMesh(Shapes.Cube());
        Mesh torus = AddMesh(Shapes.Torus(0.65f, 0.2f, 48, 24));
        Mesh poleMesh = AddMesh(Shapes.Cylinder(0.06f, 2.4f, 16));
        Mesh bulbMesh = AddMesh(Shapes.Sphere(0.16f, 16, 12));
        Mesh trunkMesh = AddMesh(Shapes.Cylinder(0.14f, 1.2f, 16));
        Mesh canopyMesh = AddMesh(Shapes.Sphere(0.85f, 24, 16));
        Mesh windowMesh = AddMesh(Shapes.Quad(0.45f, 0.6f));

        SceneObject ground = AddObject("piateta", floor, _night);
        ground.Transform.Rotation = new Vector3(-90.0f, 0.0f, 0.0f);
        ground.Tint = new Color4(0.32f, 0.34f, 0.38f, 1.0f);
        ground.ShowNormals = false;

        SceneObject pedestal = AddObject("soclu", cube, _night);
        pedestal.Transform.Position = new Vector3(0.0f, 0.45f, 0.0f);
        pedestal.Transform.Scale = new Vector3(1.4f, 0.9f, 1.4f);
        pedestal.Tint = new Color4(0.7f, 0.7f, 0.74f, 1.0f);

        SceneObject monument = AddObject("monument", torus, _night);
        monument.Transform.Position = new Vector3(0.0f, 1.75f, 0.0f);
        monument.Transform.Rotation = new Vector3(90, 0, 0);
        monument.Spin = new Vector3(0.0f, 18.0f, 0.0f);
        monument.Tint = new Color4(0.95f, 0.68f, 0.25f, 1.0f);

        AddBuilding("casa 1", cube, windowMesh, new Vector3(-5.2f, 1.5f, -6.5f), new Vector3(2.8f, 3.0f, 2.4f), new Color4(0.62f, 0.56f, 0.48f, 1.0f));
        AddBuilding("casa 2", cube, windowMesh, new Vector3(-1.2f, 2.0f, -7.2f), new Vector3(3.0f, 4.0f, 2.6f), new Color4(0.75f, 0.52f, 0.42f, 1.0f));
        AddBuilding("casa 3", cube, windowMesh, new Vector3(2.8f, 1.35f, -6.5f), new Vector3(2.6f, 2.7f, 2.3f), new Color4(0.68f, 0.7f, 0.74f, 1.0f));
        AddBuilding("casa 4", cube, windowMesh, new Vector3(6.4f, 1.8f, -5.2f), new Vector3(2.5f, 3.6f, 2.8f), new Color4(0.66f, 0.58f, 0.44f, 1.0f));

        AddTree("copac 1", trunkMesh, canopyMesh, new Vector3(-6.2f, 0.0f, 0.5f));
        AddTree("copac 2", trunkMesh, canopyMesh, new Vector3(-4.8f, 0.0f, 4.5f));
        AddTree("copac 3", trunkMesh, canopyMesh, new Vector3(5.8f, 0.0f, 1.2f));
        AddTree("copac 4", trunkMesh, canopyMesh, new Vector3(5.0f, 0.0f, 4.8f));

        for (int i = 0; i < LampCount; i++)
        {
            Vector3 p = LampPositions[i];
            SceneObject pole = AddObject($"stalp {i + 1}", poleMesh, _night);
            pole.Transform.Position = new Vector3(p.X, 1.2f, p.Z);
            pole.Tint = new Color4(0.18f, 0.18f, 0.22f, 1.0f);

            SceneObject bulb = AddObject($"bec {i + 1}", bulbMesh, Basic);
            bulb.Transform.Position = p;
            bulb.Tint = new Color4(1.0f, 0.85f, 0.45f, 1.0f);
            bulb.ShowNormals = false;
            _bulbs[i] = bulb;
        }
    }

    private void AddBuilding(string name, Mesh cube, Mesh windowMesh, Vector3 position, Vector3 scale, Color4 tint)
    {
        SceneObject building = AddObject(name, cube, _night);
        building.Transform.Position = position;
        building.Transform.Scale = scale;
        building.Tint = tint;

        float frontZ = position.Z + scale.Z * 0.5f + 0.01f;
        float topY = position.Y + scale.Y * 0.18f;
        var litWindow = new Color4(1.0f, 0.85f, 0.45f, 1.0f);

        SceneObject winTL = AddObject($"{name} fereastra tl", windowMesh, Basic);
        winTL.Transform.Position = new Vector3(position.X - scale.X * 0.22f, topY, frontZ);
        winTL.Tint = litWindow;
        winTL.ShowNormals = false;

        SceneObject winTR = AddObject($"{name} fereastra tr", windowMesh, Basic);
        winTR.Transform.Position = new Vector3(position.X + scale.X * 0.22f, topY, frontZ);
        winTR.Tint = litWindow;
        winTR.ShowNormals = false;

        SceneObject winBL = AddObject($"{name} fereastra bl", windowMesh, Basic);
        winBL.Transform.Position = new Vector3(position.X - scale.X * 0.22f, topY - scale.X * 0.5f, frontZ);
        winBL.Tint = litWindow;
        winBL.ShowNormals = false;

        SceneObject winBR = AddObject($"{name} fereastra br", windowMesh, Basic);
        winBR.Transform.Position = new Vector3(position.X + scale.X * 0.22f, topY - scale.X * 0.5f, frontZ);
        winBR.Tint = litWindow;
        winBR.ShowNormals = false;
    }

    private void AddTree(string name, Mesh trunkMesh, Mesh canopyMesh, Vector3 basePos)
    {
        SceneObject trunk = AddObject($"{name} trunchi", trunkMesh, _night);
        trunk.Transform.Position = new Vector3(basePos.X, 0.6f, basePos.Z);
        trunk.Tint = new Color4(0.32f, 0.2f, 0.12f, 1.0f);

        SceneObject canopy = AddObject($"{name} coroana", canopyMesh, _night);
        canopy.Transform.Position = new Vector3(basePos.X, 2.0f, basePos.Z);
        canopy.Transform.Scale = new Vector3(1.0f, 1.25f, 1.0f);
        canopy.Tint = new Color4(0.16f, 0.45f, 0.2f, 1.0f);
    }

    public override void Update(float dt, Input input)
    {
        base.Update(dt, input);
        _time += dt;

        if (input.WasPressed(ToggleLamps))
        {
            _lampsOn = !_lampsOn;
            float target = _lampsOn ? 1.0f : 0.0f;
            for (int i = 0; i < LampCount; i++)
            {
                _lampDelays[i] = i * 0.25f;
                _lampTweens[i].GoTo(target, 0.6f);
            }
        }

        if (input.WasPressed(ToggleFlashlight))
        {
            if (_flashlightOn)
            {
                float current = _night.Uniforms.Get<float>("uSpotPower");
                if (current > 0.01f) _savedSpotPower = current;
                _flashlightOn = false;
                _spotTween.GoTo(0.0f, 0.35f);
            }
            else
            {
                _flashlightOn = true;
                _spotTween.GoTo(_savedSpotPower, 0.35f);
            }
        }

        for (int i = 0; i < LampCount; i++)
        {
            if (_lampDelays[i] > 0.0f)
            {
                _lampDelays[i] = MathF.Max(0.0f, _lampDelays[i] - dt);
            }
            else
            {
                _lampTweens[i].Update(dt);
            }

            float power = _lampTweens[i].Scalar;
            if (power > 0.001f)
            {
                float flicker = 0.94f + 0.06f * MathF.Sin(_time * (4.5f + i * 1.7f) + i * 2.1f);
                power *= flicker;
            }

            _night.Uniforms.Set($"uLampPower[{i}]", power);
            float b = Math.Clamp(power, 0.08f, 1.0f);
            _bulbs[i].Tint = new Color4(1.0f * b, 0.85f * b, 0.45f * b, 1.0f);
        }

        if (!_spotTween.IsFinished)
        {
            _spotTween.Update(dt);
            _night.Uniforms.Set("uSpotPower", _spotTween.Scalar);
        }

        _night.Uniforms.Set("uSpotPos", Camera.Position);
        _night.Uniforms.Set("uSpotDir", Vector3.Normalize(Camera.Target - Camera.Position));
    }

    public override void SetFrameUniforms(UniformSet frame)
    {
    }

    public override IEnumerable<string> Describe()
    {
        yield return $"Obiecte        : {Objects.Count}   materiale: {Materials.Count}";
        yield return $"Luna           : intensitate {_night.Uniforms.Get<float>("uMoonStrength"):0.##}";
        yield return $"Felinare       : {(_lampsOn ? "pornite" : "stinse")}";
        yield return $"Lanterna       : {(_flashlightOn ? "pornita" : "oprita")} (putere {_night.Uniforms.Get<float>("uSpotPower"):0.##}, unghi {_night.Uniforms.Get<float>("uSpotAngle"):0.#}°)";
    }
}
