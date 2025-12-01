using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public ARDrawingManager drawingManager;
    public Image referenceSketch;
    public Slider opacitySlider;
    public Button clearButton;
    public Button[] colorButtons;
    
    // NEW: Multiple sketches support
    public Sprite[] sketchImages; // Array of all sketch images
    public Button previousButton;
    public Button nextButton;
    public Text sketchCounterText; // Optional: Shows "1/3", "2/3", etc.
    
    private int currentSketchIndex = 0;

    private Color[] colors = new Color[] 
    {
        Color.black, 
        Color.red, 
        Color.blue, 
        Color.green, 
        Color.yellow
    };

    void Start()
    {
        // Setup existing buttons
        clearButton.onClick.AddListener(() => drawingManager.ClearAllDrawings());
        
        for (int i = 0; i < colorButtons.Length; i++)
        {
            int index = i;
            colorButtons[i].onClick.AddListener(() => drawingManager.ChangeColor(colors[index]));
        }
        
        opacitySlider.onValueChanged.AddListener(OnOpacityChanged);
        OnOpacityChanged(opacitySlider.value);
        
        // NEW: Setup sketch navigation buttons
        previousButton.onClick.AddListener(ShowPreviousSketch);
        nextButton.onClick.AddListener(ShowNextSketch);
        
        // Show first sketch
        UpdateSketchDisplay();
    }

    void OnOpacityChanged(float value)
    {
        Color c = referenceSketch.color;
        c.a = value;
        referenceSketch.color = c;
    }
    
    // NEW: Navigate to previous sketch
    void ShowPreviousSketch()
    {
        currentSketchIndex--;
        
        // Loop around if going below 0
        if (currentSketchIndex < 0)
        {
            currentSketchIndex = sketchImages.Length - 1;
        }
        
        UpdateSketchDisplay();
    }
    
    // NEW: Navigate to next sketch
    void ShowNextSketch()
    {
        currentSketchIndex++;
        
        // Loop around if exceeding array length
        if (currentSketchIndex >= sketchImages.Length)
        {
            currentSketchIndex = 0;
        }
        
        UpdateSketchDisplay();
    }
    
    // NEW: Update the displayed sketch
    void UpdateSketchDisplay()
    {
        if (sketchImages.Length > 0 && currentSketchIndex < sketchImages.Length)
        {
            referenceSketch.sprite = sketchImages[currentSketchIndex];
            
            // Optional: Update counter text (e.g., "2 / 3")
            if (sketchCounterText != null)
            {
                sketchCounterText.text = (currentSketchIndex + 1) + " / " + sketchImages.Length;
            }
            
            Debug.Log("Showing sketch " + (currentSketchIndex + 1) + " of " + sketchImages.Length);
        }
    }
}