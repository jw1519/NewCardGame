using Enemy;
using Item;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MapPanel : BasePanel, ISave
{
    public Transform roomContainer;
    public GameObject roomPrefab;

    public int mapWidth = 5; // Size of the map (5x5)
    public int mapHeight = 5; // Height of the map (5x5)
    public float roomSize = 1f; // Size of each room

    public List<Sprite> roomSprites; // List of sprites for different room types, set in the inspector

    BaseRoom[,] grid;

    bool isPanelOpen = true;
    [HideInInspector] public bool canClosePanel = false;

    [SerializeField] int seedNumber;
    [SerializeField] TMP_InputField seedInputField;
    public void Start()
    {
        canClosePanel = false;
        Events.roomCleared += ClearRoom; // Subscribe to the roomCleared event
    }
    private void OnDestroy()
    {
        Events.roomCleared -= ClearRoom;
    }
    public override void OpenPanel()
    {
        if (isPanelOpen == false)
        {
            base.OpenPanel();
            foreach (Transform child in roomContainer)
            {
                if (child != null && child.GetComponent<BaseRoom>().isRevealed)
                {
                    if (child.GetComponent<BaseRoom>().isCleared == false && canClosePanel == false)
                        child.GetComponent<Button>().interactable = true; // Enable interaction with all rooms
                }
            }
            isPanelOpen = true;
        }
        else if (canClosePanel == true)
        {
            ClosePanel();
        }
    }
    public override void ClosePanel()
    {
        base.ClosePanel();
        isPanelOpen = false;

        foreach (Transform child in roomContainer)
        {
            if (child != null)
            {
                child.gameObject.GetComponent<Button>().interactable = false; // Disable interaction with all rooms
            }
        }
    }
    public void CreateNewMap()
    {
        for (int i = roomContainer.childCount - 1; i >= 0; i--)
        {
            Destroy(roomContainer.GetChild(i).gameObject);
            grid = new BaseRoom[mapWidth, mapHeight]; // Reset the grid
        }
        CreateMap();
    }
    public void SetSeed()
    {
        if (string.IsNullOrEmpty(seedInputField.text))
        {
            seedNumber = Random.Range(0, int.MaxValue); // Generate a random seed if the input field is empty
            seedInputField.text = seedNumber.ToString(); // Update the input field with the generated seed
        }
        seedNumber = int.Parse(seedInputField.text);
        Random.InitState(seedNumber); // Initialize the random number generator with the seed
        AssetManager.Instance.GetAsset("UIManager").GetComponent<UIManager>().GetPanel("PausePanel").GetComponent<PausePanel>().seedText.text = "Seed " + seedNumber.ToString();
    }

    public void CreateMap()
    {
        grid = new BaseRoom[mapWidth, mapHeight];
        for (int  x = 0; x < mapWidth; x++)
        {
            for (int y = 0; y < mapHeight; y++)
            {
                GameObject room = Instantiate(roomPrefab, new Vector2(x * roomSize - roomSize * 2, y * roomSize - roomSize * 3), Quaternion.identity);
                room.transform.localScale = Vector3.one * roomSize;
                room.transform.SetParent(roomContainer, false);
                int roomTypeRoll = Random.Range(0, 100);

                switch (roomTypeRoll)
                {
                    case int n when (n < 50):
                        if (y == mapHeight - 1)
                            grid[x, y] = room.AddComponent<BaseRoom>();
                        else
                        {
                            grid[x, y] = room.AddComponent<CombatRoom>();
                            grid[x, y].InIt(x, y, RoomType.Normal);
                            grid[x, y].SetSprite(roomSprites[0]);
                            BaseEnemy enemy = AssetManager.Instance.GetAsset("EnemyFactory").GetComponent<EnemyFactory>().GetEnemy(EnemyType.Basic);
                            room.GetComponent<CombatRoom>().RoomSetUp(enemy, 2);
                        }
                        break;
                    case int n when (n < 70):
                        if (y == mapHeight - 1)
                            grid[x, y] = room.AddComponent<BaseRoom>();
                        else
                        {
                            grid[x, y] = room.AddComponent<CombatRoom>();
                            grid[x, y].InIt(x, y, RoomType.Boss);
                            grid[x, y].SetSprite(roomSprites[1]);
                            BaseEnemy baseEnemy = AssetManager.Instance.GetAsset("EnemyFactory").GetComponent<EnemyFactory>().GetEnemy(EnemyType.Boss);
                            room.GetComponent<CombatRoom>().RoomSetUp(baseEnemy, 1);
                        }
                        break;
                    case int n when (n < 85):
                        grid[x, y] = room.AddComponent<BaseRoom>();
                        grid[x, y].InIt(x, y, RoomType.Shop);
                        grid[x, y].SetSprite(roomSprites[2]);
                        break;
                    case int n when (n < 90):
                        if (y == mapHeight - 1)
                            grid[x, y] = room.AddComponent<BaseRoom>();
                        else
                        {
                            grid[x, y] = room.AddComponent<TreasureRoom>();
                            grid[x, y].InIt(x, y, RoomType.Treasure);
                            grid[x, y].SetSprite(roomSprites[3]);
                            TreasurePanel panel = AssetManager.Instance.GetAsset("UIManager").GetComponent<UIManager>().GetPanel("TreasurePanel").GetComponent<TreasurePanel>();
                            room.GetComponent<TreasureRoom>().RoomSetUp(panel.GetRandomRelic());
                        }
                        break;
                    default:
                        grid[x, y] = room.AddComponent<BaseRoom>();
                        grid[x, y].InIt(x, y, RoomType.healOrUpgrade);
                        grid[x, y].SetSprite(roomSprites[4]);
                        break;
                }

                if (y == 0)
                {
                    grid[x, y].RevealRoom();
                }
                else if (y == mapHeight - 1)
                {
                    grid[x, y].InIt(x, y, RoomType.End);
                    grid[x, y].SetSprite(roomSprites[5]);
                }
                grid[x, y].mapPanel = this; // Set reference to MapPanel in each room
            }
        }
    }

    public void RevealAdjacentRooms(int x, int y)
    {
        // Reveal adjacent rooms (up, down, left, right)
        if (x > 0) grid[x - 1, y].RevealRoom();
        if (x < mapWidth - 1) grid[x + 1, y].RevealRoom();
        if (y > 0) grid[x, y - 1].RevealRoom();
        if (y < mapHeight - 1) grid[x, y + 1].RevealRoom();
    }
    public void ClearRoom(int x, int y)
    {
        grid[x, y].ClearRoom();
        canClosePanel = false;
        if (grid[x, y].roomType == RoomType.Normal)
        {
            CombatRoom combat = grid[x, y] as CombatRoom;
            SaveManager.Instance.AddFoundEnemy(combat.enemyToSpawn.enemyName);
        }
        else if (grid[x, y].roomType == RoomType.Boss)
        {
            CombatRoom combat = grid[x, y] as CombatRoom;
            SaveManager.Instance.AddFoundEnemy(combat.enemyToSpawn.enemyName);
        }
        OpenPanel();
    }

    public void SaveData(ref GameData data)
    {
        data.seed = seedNumber;
        foreach (BaseRoom room in grid)
        {
            if (room != null)
            {
                if (room.roomType == RoomType.Normal)
                {
                    CombatRoom combat = room as CombatRoom;
                    Debug.Log(combat);
                    GameData.RoomData roomData = new() //error here sometimes, need to fix
                    {
                        x = room.x,
                        y = room.y,
                        isCleared = room.isCleared,
                        isRevealed = room.isRevealed,
                        roomType = room.roomType,
                        componentName = combat.enemyToSpawn.enemyName,
                        enemyAmount = combat.enemyAmount,

                    };
                    data.rooms = data.rooms ?? new GameData.RoomData[mapWidth * mapHeight];
                    data.rooms[room.x * mapHeight + room.y] = roomData;
                }
                else if (room.roomType == RoomType.Boss)
                {
                    CombatRoom combat = room as CombatRoom;
                    GameData.RoomData roomData = new()
                    {
                        x = room.x,
                        y = room.y,
                        isCleared = room.isCleared,
                        isRevealed = room.isRevealed,
                        roomType = room.roomType,
                        componentName = combat.enemyToSpawn.enemyName,
                        enemyAmount = combat.enemyAmount,

                    };
                    data.rooms = data.rooms ?? new GameData.RoomData[mapWidth * mapHeight];
                    data.rooms[room.x * mapHeight + room.y] = roomData;
                }
                else if (room.roomType == RoomType.Treasure)
                {
                    TreasureRoom treasure = room as TreasureRoom;
                    GameData.RoomData roomData = new()
                    {
                        x = room.x,
                        y = room.y,
                        isCleared = room.isCleared,
                        isRevealed = room.isRevealed,
                        roomType = room.roomType,
                        componentName = treasure.treasure.itemName,
                    };
                    data.rooms = data.rooms ?? new GameData.RoomData[mapWidth * mapHeight];
                    data.rooms[room.x * mapHeight + room.y] = roomData;
                }
                else
                {
                    GameData.RoomData roomData = new()
                    {
                        x = room.x,
                        y = room.y,
                        isCleared = room.isCleared,
                        isRevealed = room.isRevealed,
                        roomType = room.roomType
                    };
                    data.rooms = data.rooms ?? new GameData.RoomData[mapWidth * mapHeight];
                    data.rooms[room.x * mapHeight + room.y] = roomData;
                }
            }
        }
    }

    public void LoadData(GameData data)
    {
        seedNumber = data.seed;
        AssetManager.Instance.GetAsset("UIManager").GetComponent<UIManager>().GetPanel("PausePanel").GetComponent<PausePanel>().seedText.text = "Seed " + seedNumber.ToString();
        CreateSavedMap(data);
    }
    private void CreateSavedMap(GameData savedData)
    {
        grid = new BaseRoom[mapWidth, mapHeight];
        for (int x = 0; x < mapWidth; x++)
        {
            for (int y = 0; y < mapHeight; y++)
            {
                GameObject room = Instantiate(roomPrefab, new Vector2(x * roomSize - roomSize * 2, y * roomSize - roomSize * 3), Quaternion.identity);
                room.transform.localScale = Vector3.one * roomSize;
                room.transform.SetParent(roomContainer, false);

                GameData.RoomData roomData = savedData.rooms[x * mapHeight + y];
                switch (roomData.roomType)
                {
                    case RoomType.Normal:
                        grid[x, y] = room.AddComponent<CombatRoom>();
                        grid[x, y].InIt(x, y, RoomType.Normal);
                        grid[x, y].SetSprite(roomSprites[0]);
                        CombatRoom combat = room.GetComponent<CombatRoom>();
                        Debug.Log(roomData.componentName);
                        string NormalcomponentName = roomData.componentName.Replace(" ", string.Empty);
                        Debug.Log(NormalcomponentName);
                        combat.RoomSetUp(Resources.Load<BaseEnemy>("EnemySO/" + NormalcomponentName), roomData.enemyAmount);
                        break;
                    case RoomType.Boss:
                        grid[x, y] = room.AddComponent<CombatRoom>();
                        grid[x, y].InIt(x, y, RoomType.Boss);
                        grid[x, y].SetSprite(roomSprites[1]);
                        CombatRoom boss = room.GetComponent<CombatRoom>();
                        Debug.Log(roomData.componentName);
                        string componentName = roomData.componentName.Replace(" ", string.Empty);
                        Debug.Log(componentName);
                        boss.RoomSetUp(Resources.Load<BaseEnemy>("EnemySO/" + componentName), roomData.enemyAmount);
                        break;
                    case RoomType.Shop:
                        grid[x, y] = room.AddComponent<BaseRoom>();
                        grid[x, y].InIt(x, y, RoomType.Shop);
                        grid[x, y].SetSprite(roomSprites[2]);
                        break;
                    case RoomType.Treasure:
                        grid[x, y] = room.AddComponent<TreasureRoom>();
                        grid[x, y].GetComponent<TreasureRoom>().RoomSetUp(Resources.Load<Relic>("RelicSO/" + roomData.componentName));
                        grid[x, y].InIt(x, y, RoomType.Treasure);
                        grid[x, y].SetSprite(roomSprites[3]);
                        break;
                    case RoomType.healOrUpgrade:
                        grid[x, y] = room.AddComponent<BaseRoom>();
                        grid[x, y].InIt(x, y, RoomType.healOrUpgrade);
                        grid[x, y].SetSprite(roomSprites[4]);
                        break;
                    case RoomType.End:
                        grid[x, y] = room.AddComponent<BaseRoom>();
                        grid[x, y].InIt(x, y, RoomType.End);
                        grid[x, y].SetSprite(roomSprites[5]);
                        break;
                }
                if (roomData.isRevealed)
                {
                    grid[x, y].RevealRoom();
                }
                grid[x, y].mapPanel = this; // Set reference to MapPanel in each room
            }
        }
        for (int x = 0; x < mapWidth; x++)
        {
            for (int y = 0; y < mapHeight; y++)
            {
                GameData.RoomData roomData = savedData.rooms[x * mapHeight + y];
                if (roomData.isCleared)
                {
                    grid[x, y].ClearRoom();
                }
            }
        }
    }
}
