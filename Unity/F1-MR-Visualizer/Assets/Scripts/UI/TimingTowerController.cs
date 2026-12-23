
using UnityEngine;
using UnityEngine.UIElements;
using System.Linq;


public class TimingTowerController : MonoBehaviour
{

    [SerializeField]
    private SessionPlayer sessionPlayer;
    [SerializeField]
    private VisualTreeAsset driverEntryTemplate;
    private PanelRenderer panelRenderer;
    private VisualElement selectedRow;

    private void Awake()
    {
        panelRenderer = GetComponent<PanelRenderer>();

        panelRenderer.RegisterUIReloadCallback(OnUIReload);

        if (sessionPlayer == null)
        {
            Debug.LogError("Error: SessionPlayer reference field in TimingTowerController is null");
            return;
        }
    }


    private void OnDestroy()
    {
        panelRenderer.UnregisterUIReloadCallback(OnUIReload);
    }

    private void OnUIReload(PanelRenderer renderer, 
                            VisualElement root, 
                            int version)
    {

        VisualElement driverList = 
            root.Q<VisualElement>("driver-list");
        
        if (driverList == null || driverEntryTemplate == null)
        {
            Debug.LogError(
                "Driver list VisualElement in the TimingTower is missing or DriverEntry template is missing."
            );

            return;
        }
        
        
        // Reset the list and selection
        driverList.Clear();
        selectedRow = null;

        int pos = 0;

        foreach (var driver in sessionPlayer.CarMarkers)
        {
            // Instantiates the driver entry default component template
            VisualElement entryComponent = 
                driverEntryTemplate.Instantiate();


            VisualElement entry = 
                entryComponent.Q<VisualElement>("driver-entry");

            Label driverName = entryComponent.Q<Label>("driver-name");

            Label position = 
                entryComponent.Q<Label>("position");

            VisualElement teamColor = 
                entryComponent.Q<VisualElement>("team-color");

            if (entry == null || driverName == null || position == null || teamColor == null)
            {
                Debug.LogError(
                    "Driver entry element(s) not found"
                );

                continue;
            }



            
            teamColor.style.backgroundColor = driver.TeamColor;
            driverName.text = driver.DriverCode;
            position.text = (pos + 1).ToString();
            pos += 1;


            // Register interaction
            entryComponent.RegisterCallback<ClickEvent>(EventTags =>
            {
                SelectDriver(entry, driverName);
            }
            );

            // Add default appearance to class list for failsafe
            entry.AddToClassList("driver-entry");


            // Add the driver entry component instance to the window
            driverList.Add(entryComponent);

        }
    }

    private void SelectDriver(VisualElement entry, Label driverName)
    {
        // Deselect the previously selected row
        if (selectedRow != null)
        {
            selectedRow.RemoveFromClassList("driver-entry--selected");
        }

        // Store the newly selected row
        selectedRow = entry;

        // Apply its selected appearance
        selectedRow.AddToClassList(
            "driver-entry--selected"
        );

        sessionPlayer.selectedCar = sessionPlayer.CarMarkers .FirstOrDefault(car => car.DriverCode == driverName.text);

        Debug.Log(
            "Selected driver: " +
            entry.Q<Label>("driver-name").text);
        
    }

}
