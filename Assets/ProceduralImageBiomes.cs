using System;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class ProceduralImageBiomes : MonoBehaviour
{
    [Header("Referência para a Image na UI")]
    public Image targetImage;

    [Header("Tamanho da Imagem")]
    [SerializeField] private int width = 128;
    [SerializeField] private int height = 128;

    [Header("Configurações aleatório")] 
    [SerializeField] private bool useSpecificSeed = true;
    [SerializeField] private string specificSeed = "";
    
    [Header("Mapa de altura")]
    [SerializeField] private float perlinHeightBaseScale = 10f;
    [SerializeField] private float perlinHeightRandomRange = 1f;
    private float _heightScale;
    private float _heightOffsetX;
    private float _heightOffsetY;
    
    [Header("Radial height fade")]
    [SerializeField] private bool radialFade = false;
    [SerializeField, Range(0f, .5f)] private float minimumRadiusFade = 0.5f;
    [SerializeField, Range(0f, .5f)] private float maximumRadiusFade = 0.5f;

    [Header("Mapa de vegetação")]
    [SerializeField] private float perlinVegetationBaseScale = 10f;
    [SerializeField] private float perlinVegetationRandomRange = 1f;
    [SerializeField] private Color soilColor = new Color(0.45f, 0.32f, 0.18f); // marrom-terra
    [SerializeField, Range(0f, 1f)] private float maximumSoilAt = 0.2f;
    [SerializeField] private Color grassColor = new Color(0.2f, 0.6f, 0.2f);  // verde
    [SerializeField, Range(0f, 1f)] private float maximumGrassAt = 0.4f;
    [SerializeField] private Color treeColor = new Color(0.1f, 0.4f, 0.1f);   // verde-escuro
    private float _vegetationScale;
    private float _vegetationOffsetX;
    private float _vegetationOffsetY;
    
    [Header("Montanhas")]
    [SerializeField] private float perlinMountainBaseScale = 10f;
    [SerializeField] private float perlinMountainRandomRange = 1f;
    [SerializeField] private float mountainHeightMultiplicationAtMax = 20f;
    [SerializeField, Range(0f, 1f)] private float mountainProportion = 0.5f;
    private float _mountainScale;
    private float _mountainOffsetX;
    private float _mountainOffsetY;

    [Header("Bioma por altura")]
    [SerializeField] private bool heightBiome = false;
    [SerializeField, Range(0f, 20f)] private float deepWaterMaximum = 0.2f;
    [SerializeField, Range(0f, 20f)] private float shallowWaterMaximum = 0.35f;
    [SerializeField, Range(0f, 20f)] private float sandMaximum = 0.4f;
    [SerializeField, Range(0f, 20f)] private float grassMaximum = 1f;
    [SerializeField, Range(0f, 20f)] private float mountainMaximum = 15f;
    // [SerializeField, Range(0f, 1f)] private float peakMaximum = 1f;
    [SerializeField] private Color deepWaterColor = Color.blue;
    [SerializeField] private Color shallowWaterColor = Color.cyan;
    [SerializeField] private Color sandWaterColor = Color.yellow;
    //[SerializeField] private Color grassWaterColor = Color.green;
    [SerializeField] private Color mountainWaterColor = Color.gray;
    [SerializeField] private Color mountainBaseColor = new Color(0.35f, 0.35f, 0.35f); // Cinza escuro (base)
    [SerializeField] private Color mountainPeakColor = new Color(0.8f, 0.8f, 0.8f);   // Cinza claro (topo)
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
    
    #region PerlinNoise

    public void HeightMap()
    {
        ApplySeed();
        
        // Cria uma nova textura vazia
        var texture = new Texture2D(width, height);

        // Aplica o seed como deslocamento
        //// O caractere "_" não influencia em nada no numero, apenas na legibilidade 10000000000 e 10_000_000_000 são o mesmo numero, mas o da direita é beeeem mais fácil de entender
        _heightOffsetX = Random.Range(-10_000f, +10_000f);
        _heightOffsetY = Random.Range(-10_000f, +10_000f); 

        _heightScale = perlinHeightBaseScale + Random.Range(-perlinHeightRandomRange / 2f, +perlinHeightRandomRange / 2f);

        // Percorre cada pixel da imagem
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                var c = HeightAt(x, y);
                var color = new Color(c, c, c);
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
    private float HeightAt(int posX, int posY)
    {
        // Calcula coordenadas normalizadas (0–1)
        float frequency = 1f / Mathf.Max(0.0001f, _heightScale);
        float xCoord = (float)posX / width * frequency + _heightOffsetX;
        float yCoord = (float)posY / height * frequency + _heightOffsetY;

        // Calcula o valor do ruído (0–1)
        float sample = Mathf.PerlinNoise(xCoord, yCoord);
        if (radialFade) sample *= RadialLerpFade(posX,posY);

        return sample;
    }

    public void VegetationMap()
    {
        ApplySeed();

        // Cria nova textura vazia
        var texture = new Texture2D(width, height);

        // Offsets aleatórios baseados na seed
        _vegetationOffsetX = Random.Range(-10_000f, +10_000f);
        _vegetationOffsetY = Random.Range(-10_000f, +10_000f);

        // Escala de ruído
        _vegetationScale = perlinVegetationBaseScale +
                           Random.Range(-perlinVegetationRandomRange / 2f, +perlinVegetationRandomRange / 2f);

        // Gera pixels
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                float value = VegetationValueAt(x, y);
                Color color;

                if (value < 0.2f)
                {
                    // Terra: quanto maior o valor, mais clara
                    float t = Mathf.InverseLerp(0.0f, 0.2f, value);
                    color = Color.Lerp(soilColor * 0.6f, soilColor, t);
                }
                else if (value < 0.5f)
                {
                    // Grama: interpolação entre verde claro e forte
                    float t = Mathf.InverseLerp(0.2f, 0.5f, value);
                    color = Color.Lerp(grassColor * 0.7f, grassColor, t);
                }
                else
                {
                    // Árvores: quanto maior, mais escuro e saturado
                    float t = Mathf.InverseLerp(0.5f, 1.0f, value);
                    color = Color.Lerp(treeColor * 0.8f, treeColor, t);
                }

                texture.SetPixel(x, y, color);
            }
        }

        texture.Apply();

        Sprite sprite = Sprite.Create(
            texture,
            new Rect(0, 0, width, height),
            new Vector2(0.5f, 0.5f)
        );

        targetImage.sprite = sprite;
    }


    private float VegetationValueAt(int posX, int posY)
    {
        // Calcula coordenadas normalizadas (0–1)
        float frequency = 1f / Mathf.Max(0.0001f, _vegetationScale);
        float xCoord = (float)posX / width * frequency + _vegetationOffsetX;
        float yCoord = (float)posY / height * frequency + _vegetationOffsetY;

        // Calcula o ruído base
        float sample = Mathf.PerlinNoise(xCoord, yCoord);

        // Aplica fade radial se estiver ativo
        if (radialFade)
            sample *= RadialLerpFade(posX, posY);

        return sample;
    }
    
    public void MountainMap()
    {
        ApplySeed();
        
        // Cria uma nova textura vazia
        var texture = new Texture2D(width, height);

        // Aplica o seed como deslocamento
        //// O caractere "_" não influencia em nada no numero, apenas na legibilidade 10000000000 e 10_000_000_000 são o mesmo numero, mas o da direita é beeeem mais fácil de entender
        _mountainOffsetX = Random.Range(-10_000f, +10_000f);
        _mountainOffsetY = Random.Range(-10_000f, +10_000f); 

        _mountainScale = perlinMountainBaseScale + Random.Range(-perlinMountainRandomRange / 2f, +perlinMountainRandomRange / 2f);

        // Percorre cada pixel da imagem
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                var c = MoutainAt(x, y);
                var color = new Color(c, c, c);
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
    private float MoutainAt(int posX, int posY)
    {
        // Calcula coordenadas normalizadas (0–1)
        var frequency = 1f / Mathf.Max(0.0001f, _mountainScale);
        var xCoord = (float)posX / width * frequency + _mountainOffsetX;
        var yCoord = (float)posY / height * frequency + _mountainOffsetY;
        
        // Calcula o valor do ruído (0–1)
        var sample = Mathf.PerlinNoise(xCoord, yCoord);
        
        // Manipulação do ruído para detalhar regiões de montanha
        float normalizador = 1f / Mathf.Max(0.0001f, 1f - mountainProportion);
        sample = Mathf.Clamp01((sample - mountainProportion)*normalizador);
        
        if (radialFade) sample *= RadialLerpFade(posX,posY);    // Montanhas menos prováveis perto da costa

        return sample;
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
            return Color.magenta;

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
    
    public void GenerateMap()
{
    ApplySeed();

    var texture = new Texture2D(width, height);

    // --- Gerar offsets e escalas para cada mapa ---
    // Altura
    _heightOffsetX = Random.Range(-10_000f, +10_000f);
    _heightOffsetY = Random.Range(-10_000f, +10_000f);
    _heightScale = perlinHeightBaseScale + Random.Range(-perlinHeightRandomRange / 2f, +perlinHeightRandomRange / 2f);

    // Montanha
    _mountainOffsetX = Random.Range(-10_000f, +10_000f);
    _mountainOffsetY = Random.Range(-10_000f, +10_000f);
    _mountainScale = perlinMountainBaseScale + Random.Range(-perlinMountainRandomRange / 2f, +perlinMountainRandomRange / 2f);

    // Vegetação
    _vegetationOffsetX = Random.Range(-10_000f, +10_000f);
    _vegetationOffsetY = Random.Range(-10_000f, +10_000f);
    _vegetationScale = perlinVegetationBaseScale + Random.Range(-perlinVegetationRandomRange / 2f, +perlinVegetationRandomRange / 2f);

    // --- Geração pixel a pixel ---
    for (int x = 0; x < width; x++)
    {
        for (int y = 0; y < height; y++)
        {
            // --- Altura base ---
            float heightValue = HeightAt(x, y);

            // --- Montanha ---
            float mountainValue = MoutainAt(x, y);
            if (mountainValue > 0f)
            {
                float multiplier = Mathf.Lerp(1f, mountainHeightMultiplicationAtMax, mountainValue);
                heightValue *= multiplier;
            }

            // --- Escolha de cor por altura (padrão) ---
            Color color;

            if (heightValue <= deepWaterMaximum)
            {
                color = deepWaterColor;
            }
            else if (heightValue <= shallowWaterMaximum)
            {
                color = shallowWaterColor;
            }
            else if (heightValue <= sandMaximum)
            {
                color = sandWaterColor;
            }
            else if (heightValue <= grassMaximum)
            {
                // --- Vegetação (apenas na faixa de grama) ---
                float vegetationValue = VegetationValueAt(x, y) * heightValue;

                if (vegetationValue < maximumSoilAt)
                {
                    float t = Mathf.InverseLerp(0.0f, maximumSoilAt, vegetationValue);
                    color = Color.Lerp(soilColor * 0.6f, soilColor, t);
                }
                else if (vegetationValue < maximumGrassAt)
                {
                    float t = Mathf.InverseLerp(maximumSoilAt, maximumGrassAt, vegetationValue);
                    color = Color.Lerp(soilColor, treeColor*0.8f, t);
                }
                else
                {
                    float t = Mathf.InverseLerp(maximumGrassAt, 1.0f, vegetationValue);
                    color = Color.Lerp(treeColor * 0.8f, treeColor, t);
                }
                
            }
            else if (heightValue <= mountainMaximum)
            {
                // --- FADE DE MONTANHA ---
                // Interpolação entre a base da montanha e o pico
                float t = Mathf.InverseLerp(grassMaximum, mountainMaximum, heightValue);
                color = Color.Lerp(mountainBaseColor, mountainPeakColor, t);
            }
            else
            {
                // Pico nevado
                color = peakWaterColor;
            }

            texture.SetPixel(x, y, color);
        }
    }

    texture.Apply();

    Sprite sprite = Sprite.Create(
        texture,
        new Rect(0, 0, width, height),
        new Vector2(0.5f, 0.5f)
    );

    targetImage.sprite = sprite;
}



    #endregion
}
