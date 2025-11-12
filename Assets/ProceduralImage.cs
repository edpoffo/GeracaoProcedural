using System;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class ProceduralImage : MonoBehaviour
{
    [Header("Referência para a Image na UI")]
    public Image targetImage;

    [Header("Tamanho da Imagem")]
    [SerializeField] private int width = 128;
    [SerializeField] private int height = 128;

    [Header("Configurações aleatório")] 
    [SerializeField] private bool useSpecificSeed = true;
    [SerializeField] private string specificSeed = "";

    [Space(10f)]
    [SerializeField] private float perlinBaseScale = 10f;
    [SerializeField] private float perlinRandomRange = 1f;
    
    [Header("Radial fade")]
    [SerializeField] private bool radialFade = false;
    [SerializeField, Range(0f, .5f)] private float minimumRadiusFade = 0.5f;
    [SerializeField, Range(0f, .5f)] private float maximumRadiusFade = 0.5f;

    [Header("Bioma por altura")]
    [SerializeField] private bool heightBiome = false;
    [SerializeField, Range(0f, 1f)] private float deepWaterMaximum = 0.2f;
    [SerializeField, Range(0f, 1f)] private float shallowWaterMaximum = 0.35f;
    [SerializeField, Range(0f, 1f)] private float sandMaximum = 0.4f;
    [SerializeField, Range(0f, 1f)] private float grassMaximum = 0.6f;
    [SerializeField, Range(0f, 1f)] private float mountainMaximum = .9f;
    // [SerializeField, Range(0f, 1f)] private float peakMaximum = 1f;
    [SerializeField] private Color deepWaterColor = Color.blue;
    [SerializeField] private Color shallowWaterColor = Color.cyan;
    [SerializeField] private Color sandWaterColor = Color.yellow;
    [SerializeField] private Color grassWaterColor = Color.green;
    [SerializeField] private Color mountainWaterColor = Color.gray;
    [SerializeField] private Color peakWaterColor = Color.white;
    
    
    private void Awake()
    {
        targetImage = GetComponent<Image>();
    }

    private void ApplySeed()
    {
        var seed = useSpecificSeed
            ? specificSeed.GetHashCode()
            : DateTime.Now.Millisecond * DateTime.Now.Second * DateTime.Now.Minute * DateTime.Now.Hour;
        
        Random.InitState(seed);
    }

    #region Pixels aleatórios

    public void GenerateRandomImage()
    {
        ApplySeed();
        
        // Cria uma nova textura vazia
        Texture2D texture = new Texture2D(width, height);

        // Para cada pixel, escolhe uma cor aleatória
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                // Gera três componentes aleatórios (RGB)
                var sample = Random.Range(0f, 1f);
                if (radialFade) sample *= RadialLerpFade(x,y);
                
                // Cria a cor e aplica no pixel
                Color color = new Color(sample, sample, sample);
                if (heightBiome) color=GetBiomeColor(sample);
                
                texture.SetPixel(x, y, color);
            }
        }

        // Aplica as mudanças à textura
        texture.Apply();

        // Cria um Sprite a partir da textura
        var sprite = Sprite.Create(
            texture,
            new Rect(0, 0, width, height),
            new Vector2(0.5f, 0.5f)
        );

        // Atribui o Sprite à Image da UI
        targetImage = GetComponent<Image>();
        targetImage.sprite = sprite;
    }

    #endregion

    #region PerlinNoise

    public void GenerateRandomPerlinImage()
    {
        ApplySeed();
        
        // Cria uma nova textura vazia
        var texture = new Texture2D(width, height);

        // Aplica o seed como deslocamento
        //// O caractere "_" não influencia em nada no numero, apenas na legibilidade 10000000000 e 10_000_000_000 são o mesmo numero, mas o da direita é beeeem mais fácil de entender
        var offsetX = Random.Range(-10_000f, +10_000f);
        var offsetY = Random.Range(-10_000f, +10_000f); 

        var scale = perlinBaseScale + Random.Range(-perlinRandomRange / 2f, +perlinRandomRange / 2f);

        // Percorre cada pixel da imagem
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                // Calcula coordenadas normalizadas (0–1)
                float frequency = 1f / Mathf.Max(0.0001f, scale);
                float xCoord = (float)x / width * frequency + offsetX;
                float yCoord = (float)y / height * frequency + offsetY;

                // Calcula o valor do ruído (0–1)
                float sample = Mathf.PerlinNoise(xCoord, yCoord);
                if (radialFade) sample *= RadialLerpFade(x,y);
                
                // Cria uma cor em tons de cinza com base no valor
                Color color = new Color(sample, sample, sample);
                if (heightBiome) color=GetBiomeColor(sample);
                
                // Define o pixel
                texture.SetPixel(x, y, color);
            }
        }

        // Aplica todas as mudanças à textura
        texture.Apply();

        // Cria um Sprite a partir da textura
        Sprite sprite = Sprite.Create(
            texture,
            new Rect(0, 0, width, height),
            new Vector2(0.5f, 0.5f)
        );

        // Aplica o sprite na UI
        targetImage.sprite = sprite;
    }

    private Color GetBiomeColor(float sample)
    {
        // Caso o sistema de biomas esteja desativado, apenas retorna tons de cinza
        if (!heightBiome)
            return new Color(sample, sample, sample);

        // Faixas de altura (de baixo para cima)
        if (sample <= deepWaterMaximum)
            return deepWaterColor;

        if (sample <= shallowWaterMaximum)
            return shallowWaterColor;

        if (sample <= sandMaximum)
            return sandWaterColor;

        if (sample <= grassMaximum)
            return grassWaterColor;

        if (sample <= mountainMaximum)
            return mountainWaterColor;

        // Acima de tudo: pico
        return peakWaterColor;
    }

    private float RadialLerpFade(float coordX, float coordY)
    {
        var centerX = width / 2f;
        var centerY = height / 2f;

        var positionCenterDistance = Vector2.Distance(new Vector2(centerX, centerY), new Vector2(coordX, coordY));
        var fadeValue = Mathf.InverseLerp(maximumRadiusFade*height, minimumRadiusFade*width, positionCenterDistance);
        
        return fadeValue;
    }

    #endregion
}
