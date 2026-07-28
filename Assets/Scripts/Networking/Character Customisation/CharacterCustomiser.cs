using TMPro;
using UnityEngine;

public class CharacterCustomiser : MonoBehaviour
{
    public static CharacterCustomiser Instance {  get; private set; }

    [Header("Scriptable Object")]
    [SerializeField] private CustomiserSO types;

    [Header("Body")]
    [SerializeField] private MeshFilter body;
    [SerializeField] private Material bodyMaterial;
    [SerializeField] private TextMeshProUGUI bodyText;

    [Header("Hat")]
    [SerializeField] private Transform hatTransform;
    [SerializeField] private MeshFilter hat;
    [SerializeField] private Material hatMaterial;
    [SerializeField] private TextMeshProUGUI hatText;

    [Header("Colour")]
    [SerializeField] private TextMeshProUGUI colourText;

    private int currentBodyIndex = 0;
    private int currentHatIndex = 0;
    private int currentColourIndex = 0;

    private void Awake()
    {
        Instance = this;
    }

    public void Default()
    {
        // Text
        bodyText.text = types.bodyTypesSO[0].typeName;
        colourText.text = types.coloursSO[0].typeName;
        hatText.text = types.hatTypesSO[0].typeName;
        // Body
        body.sharedMesh = types.bodyTypesSO[0].mesh;
        bodyMaterial.color = types.coloursSO[0].colour;
        // Hat
        hat.sharedMesh = types.hatTypesSO[0].mesh;
        hatTransform.localPosition = types.bodyTypesSO[currentBodyIndex].hatHeight;
    }

    #region BODY
    public void ChangeBodyRightArrow()
    {
        currentBodyIndex++;
        if(currentBodyIndex >= types.bodyTypesSO.Length)
        {
            currentBodyIndex = 0; // Loop back to the first body type
        }

        body.sharedMesh = types.bodyTypesSO[currentBodyIndex].mesh;
        bodyText.text = types.bodyTypesSO[currentBodyIndex].typeName;

        hatTransform.localPosition = types.bodyTypesSO[currentBodyIndex].hatHeight;
    }
    public void ChangeBodyLeftArrow()
    {
        currentBodyIndex--;
        if (currentBodyIndex < 0)
        {
            currentBodyIndex = types.bodyTypesSO.Length - 1; // Loop back to the last body type
        }

        body.sharedMesh = types.bodyTypesSO[currentBodyIndex].mesh;
        bodyText.text = types.bodyTypesSO[currentBodyIndex].typeName;

        hatTransform.localPosition = types.bodyTypesSO[currentBodyIndex].hatHeight;
    }
    #endregion

    #region HAT

    public void ChangeHatRightArrow()
    {
        currentHatIndex++;
        if(currentHatIndex >= types.hatTypesSO.Length)
        {
            currentHatIndex = 0;
        }

        hat.sharedMesh = types.hatTypesSO[currentHatIndex].mesh;
        hatText.text = types.hatTypesSO[currentHatIndex].typeName;

        hatTransform.localPosition = types.bodyTypesSO[currentBodyIndex].hatHeight;
    }

    public void ChangeHatLeftArrow()
    {
        currentHatIndex--;
        if(currentHatIndex < 0)
        {
            currentHatIndex = types.hatTypesSO.Length - 1;
        }
        hat.sharedMesh = types.hatTypesSO[currentHatIndex].mesh;
        hatText.text = types.hatTypesSO[currentHatIndex].typeName;

        hatTransform.localPosition = types.bodyTypesSO[currentBodyIndex].hatHeight;
    }

    #endregion

    #region COLOUR
    public void ChangeColourRightArrow()
    {
        currentColourIndex++;
        if (currentColourIndex >= types.coloursSO.Length)
        {
            currentColourIndex = 0; // Loop back to the first colour
        }

        bodyMaterial.color = types.coloursSO[currentColourIndex].colour;
        colourText.text = types.coloursSO[currentColourIndex].typeName;
    }

    public void ChangeColourLeftArrow()
    {
        currentColourIndex--;
        if (currentColourIndex < 0)
        {
            currentColourIndex = types.coloursSO.Length - 1; // Loop back to the last colour
        }

        bodyMaterial.color = types.coloursSO[currentColourIndex].colour;
        colourText.text = types.coloursSO[currentColourIndex].typeName;
    }
    #endregion

    public void SetAppearence(string savedBodyType, string savedColourType, string savedHatType)
    {
        // Body
        for (int i = 0; i < types.bodyTypesSO.Length; i++)
        {
            if (types.bodyTypesSO[i].typeName == savedBodyType)
            {
                body.sharedMesh = types.bodyTypesSO[i].mesh;
                hatTransform.localPosition = types.bodyTypesSO[i].hatHeight;
                bodyText.text = savedBodyType;
                currentBodyIndex = i;
                break;
            }
        }

        // Colours
        for (int i = 0; i < types.coloursSO.Length; i++)
        {
            if (types.coloursSO[i].typeName == savedColourType)
            {
                bodyMaterial.color = types.coloursSO[i].colour;
                colourText.text = savedColourType;
                currentColourIndex = i;
                break;
            }
        }

        // Hat
        for (int i = 0; i < types.hatTypesSO.Length; i++)
        {
            if (types.hatTypesSO[i].typeName == savedHatType)
            {
                hat.sharedMesh = types.hatTypesSO[i].mesh;
                hatText.text = savedHatType;
                currentHatIndex = i;
                break;
            }
        }
    }

    public string GetBodyText()
    {
        return bodyText.text;
    }

    public string GetHatText()
    {
        return hatText.text;
    }

    public string GetColourText()
    {
        return colourText.text;
    }

    public CustomiserSO GetTypes()
    {
        return types;
    }
}

