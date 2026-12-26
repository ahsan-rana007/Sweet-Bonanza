using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public enum GameState{
    wait,
    move
}


public class Board : MonoBehaviour {


    public GameState currentState = GameState.move;
    public int width;
    public int height;
    public int offSet;
    public GameObject tilePrefab;
    public GameObject[] dots;
    public GameObject destroyParticle;
    private BackgroundTile[,] allTiles;
    public GameObject[,] allDots;
    public Dot currentDot;
    private FindMatches findMatches;
    private int localId;
    public int[] dotOccurance = new int[8];
    public List<GameObject> objectsToBeRemoved = new List<GameObject>();
    public int fruitNumber =10;
    public bool start = true;
    public Button respawnButton;
    public int tempCheck;

    public GameObject OnButton;
    public GameObject OffButton;
    public bool buttonState;
    public SoundManager soundManage;
    //public List<GameObject> allObjects = new List<GameObject>();



	// Use this for initialization
	void Start () {
        findMatches = FindObjectOfType<FindMatches>();
        allTiles = new BackgroundTile[width, height];
        allDots = new GameObject[width, height];
        SetUp();

        //for destroying and creating random again
        StartCoroutine(destroyAll());
    }
    

    void countOccurance()
    {
        int temp = this.gameObject.transform.childCount;
        GameObject current = this.gameObject;

        localId = 1000;

        //initialize
        for (int i = 0; i < dotOccurance.Length; i++)
        {
            dotOccurance[i] = 0;
        }
        objectsToBeRemoved.Clear();


        // populate
        for (int i=0; i<temp; i++)
        {
            GameObject tempObj = current.transform.GetChild(i).gameObject;
            Dot dots = tempObj.GetComponent<Dot>();

            if(dots != null)
            {
                if (dots.dot0)
                {
                    dotOccurance[0]++;
                }
                if (dots.dot1)
                {
                    dotOccurance[1]++;
                }
                if (dots.dot2)
                {
                    dotOccurance[2]++;
                }
                if (dots.dot3)
                {
                    dotOccurance[3]++;
                }
                if (dots.dot4)
                {
                    dotOccurance[4]++;
                }
                if (dots.dot5)
                {
                    dotOccurance[5]++;
                }
                if (dots.dot6)
                {
                    dotOccurance[6]++;
                }
                if (dots.dot7)
                {
                    dotOccurance[7]++;
                }
                if (dots.dot8)
                {
                    dotOccurance[8]++;
                }
                if (dots.dot9)
                {
                    dotOccurance[9]++;
                }
            }            
        }

        for (int i = 0; i < dotOccurance.Length; i++)
        {
            if (dotOccurance[i] >=fruitNumber)
            {
                localId = i;

                // money multiplication logic to be implemented here
                //if(moneyMultiplier.instance.arrayReturn(dotOccurance[i]) != null)
                //{
                //    float[] tempArray = moneyMultiplier.instance.arrayReturn(dotOccurance[i]);
                //    moneyMultiplier.instance.winningAmount = moneyMultiplier.instance.winningAmount + tempArray[i];
                //    moneyMultiplier.instance.winningAmountUI.text = moneyMultiplier.instance.winningAmount.ToString();
                //}
                
                if(!buttonState)
                {

                    float betOffset = GameData.bet / 2;
                    float[] tempArray = moneyMultiplier.instance.arrayReturn(dotOccurance[i]);
                    GameData.win = GameData.win + tempArray[i] + betOffset;
                    
                }
                else
                {
                    

                    float betOffset = GameData.bet / 2;
                    float[] tempArray = moneyMultiplier.instance.arrayReturn(dotOccurance[i]);
                    GameData.win = GameData.win + 2*tempArray[i] + betOffset;
                }
            }
        }

        //identify and turnoff
        for (int i = 0; i < temp; i++)
        {
            GameObject tempObj = current.transform.GetChild(i).gameObject;
            Dot dots = tempObj.GetComponent<Dot>();

            if(dots != null)
            {
                if (localId == 0 && dots.dot0)
                {
                    objectsToBeRemoved.Add(tempObj);
                }
                if (localId == 1 && dots.dot1)
                {
                    objectsToBeRemoved.Add(tempObj);
                }
                if (localId == 2 && dots.dot2)
                {
                    objectsToBeRemoved.Add(tempObj);
                }
                if (localId == 3 && dots.dot3)
                {
                    objectsToBeRemoved.Add(tempObj);
                }
                if (localId == 4 && dots.dot4)
                {
                    objectsToBeRemoved.Add(tempObj);
                }
                if (localId == 5 && dots.dot5)
                {
                    objectsToBeRemoved.Add(tempObj); 
                }
                if (localId == 6 && dots.dot6)
                {
                    objectsToBeRemoved.Add(tempObj);
                }
                if (localId == 7 && dots.dot7)
                {
                    objectsToBeRemoved.Add(tempObj);
                }
                if(localId == 8 && dots.dot8)
                {
                    objectsToBeRemoved.Add(tempObj);
                }
                if (localId == 9 && dots.dot9)
                {
                    objectsToBeRemoved.Add(tempObj);
                }
            }
            
        }

        Debug.Log("count occurance");
    }
	
    IEnumerator destroyAll()
    {
        yield return new WaitForSeconds(1f);
        destroyChildRespawnAll(true);

        yield return new WaitForSeconds(1f);
        StartCoroutine(DecreaseRowCo(true));

        //yield return new WaitForSeconds(3f);
        ////destroyChildRespawnAll(false);

        //yield return new WaitForSeconds(1f);
        ////SetUp();
        ////StartCoroutine(destroyAll());
    }

    IEnumerator destroyRealONe()
    {
        yield return new WaitForSeconds(1f);
        destroyChildRespawnAll(false);

        yield return new WaitForSeconds(1f);
        SetUp();
        StartCoroutine(destroyAll());
    }

    private void destroyChildRespawnAll(bool given)
    {
        GameObject current = this.gameObject;

        if(given)
        {
            for (int i = 0; i <objectsToBeRemoved.Count; i++)
            {
                //set animation bool true
                objectsToBeRemoved[i].gameObject.GetComponent<Animation>().Play();
                GameObject particle= null;
                StartCoroutine(animateWhenIdentified(particle, i));
            }
        }

        if(!given)
        {
            for (int i = 0; i < current.transform.childCount; i++)
            {
                GameObject temp = current.transform.GetChild(i).gameObject;
                GameObject particle = Instantiate(destroyParticle,
                                                 temp.transform.position,
                                                 Quaternion.identity);
                Destroy(particle, .5f);
                Destroy(temp);
            }

            
        }
    }

    IEnumerator animateWhenIdentified(GameObject particle, int i)
    {
        yield return new WaitForSeconds(0.75f);
        particle = Instantiate(destroyParticle,
                                                objectsToBeRemoved[i].transform.position,
                                                Quaternion.identity);

        soundManage.onMatchSound();
        Destroy(particle, .5f);
        Destroy(objectsToBeRemoved[i]);
    }


    private void SetUp(){
        for (int i = 0; i < width; i ++){
            for (int j = 0; j < height; j ++){
                Vector2 tempPosition = new Vector2(i, j + offSet);
                GameObject backgroundTile = Instantiate(tilePrefab, tempPosition,Quaternion.identity) as GameObject;
                backgroundTile.transform.parent = this.transform;
                backgroundTile.name = "( " + i + ", " + j + " )";

                int dotToUse = Random.Range(0, dots.Length);

                int maxIterations = 0;

                while(MatchesAt(i, j, dots[dotToUse]) && maxIterations < 100){
                    dotToUse = Random.Range(0, dots.Length);
                    maxIterations++;
                    Debug.Log(maxIterations);
                }
                maxIterations = 0;
                
                GameObject dot = Instantiate(dots[dotToUse], tempPosition, Quaternion.identity);
                dot.GetComponent<Dot>().row = j;
                dot.GetComponent<Dot>().column = i;
                dot.transform.parent = this.transform;
                dot.name = "( " + i + ", " + j + " )";
                allDots[i, j] = dot;
            }

        }

        countOccurance();
        if(checkDestructionStop())
        {
            start = true;
        }
        else
        {
            start = false;
        }
        fruitNumber = moneyMultiplier.instance.startLevel;
        Debug.Log("setup");
    }

    private bool MatchesAt(int column, int row, GameObject piece){
        if(column > 1 && row > 1){
            if(allDots[column -1, row].tag == piece.tag && allDots[column -2, row].tag == piece.tag){
                return true;
            }
            if (allDots[column, row-1].tag == piece.tag && allDots[column, row-2].tag == piece.tag)
            {
                return true;
            }

        }else if(column <= 1 || row <= 1){
            if(row > 1){
                if(allDots[column, row - 1].tag == piece.tag && allDots[column, row -2].tag == piece.tag){
                    return true;
                }
            }
            if (column > 1)
            {
                if (allDots[column-1, row].tag == piece.tag && allDots[column-2, row].tag == piece.tag)
                {
                    return true;
                }
            }
        }

        return false;
    }

    private void DestroyMatchesAt(int column, int row){
        if(allDots[column, row].GetComponent<Dot>().isMatched){
            //How many elements are in the matched pieces list from findmatches?
            if(findMatches.currentMatches.Count == 4 || findMatches.currentMatches.Count == 7){
                findMatches.CheckBombs();
            }

            GameObject particle = Instantiate(destroyParticle, 
                                              allDots[column, row].transform.position, 
                                              Quaternion.identity);
            Destroy(particle, .5f);
            Destroy(allDots[column, row]);
            allDots[column, row] = null;
        }
    }

    public void DestroyMatches(){
        for (int i = 0; i < width; i ++){
            for (int j = 0; j < height; j++){
                if (allDots[i, j] != null){
                    
                    DestroyMatchesAt(i, j);
                }
            }
        }
        findMatches.currentMatches.Clear();
        StartCoroutine(DecreaseRowCo(true));
    }

    private IEnumerator DecreaseRowCo(bool check){
        int nullCount = 0;

        //fruitNumber = moneyMultiplier.instance.restLevel;
        for (int i = 0; i < width; i ++){
            for (int j = 0; j < height; j ++){
                if(allDots[i, j] == null){
                    nullCount++;
                }else if(nullCount > 0){
                    allDots[i, j].GetComponent<Dot>().row -= nullCount;
                    allDots[i, j] = null;
                }
            }
            nullCount = 0;
        }
        yield return new WaitForSeconds(.4f);
        if(check)
        StartCoroutine(FillBoardCo());

        Debug.Log("decrease row");
    }


    //last function of all that happens at last 
    private void RefillBoard(){
        for (int i = 0; i < width; i ++){
            for (int j = 0; j < height; j ++){
                if(allDots[i, j] == null){
                    Vector2 tempPosition = new Vector2(i, j + offSet);
                    int dotToUse = Random.Range(0, dots.Length);
                    GameObject piece = Instantiate(dots[dotToUse], tempPosition, Quaternion.identity);
                    allDots[i, j] = piece;
                    piece.GetComponent<Dot>().row = j;
                    piece.GetComponent<Dot>().column = i;
                    piece.transform.parent = this.transform;
                    piece.name = "( " + i + ", " + j + " )";
                    allDots[i, j] = piece;
                }
            }
        }
        //functionality for activating the button again only if there is none more than 11 same objects
        if (checkDestructionStop())
        {
            if(GameData.credit>0)
            {
                for(int i =0; i< moneyMultiplier.instance.AllButtons.Count; i++)
                {
                    moneyMultiplier.instance.AllButtons[i].GetComponent<Button>().interactable = true;
                }
                if(buttonState)
                {
                    offInt();
                }
                //respawnButton.interactable = true;
                start = true;

                //for adding win amount to total amount
                GameData.credit = GameData.getCredit();
                GameData.credit += GameData.win;
                GameData.win = 0;

                GameData.setCredit(GameData.credit);

            }
        }
        else
        {
            start = false;
        }
        Debug.Log("refill board");
    }

    private bool MatchesOnBoard(){
        for (int i = 0; i < width; i ++){
            for (int j = 0; j < height; j ++){
                if(allDots[i, j]!= null){
                    if(allDots[i, j].GetComponent<Dot>().isMatched){
                        return true;
                    }
                }
            }
        }
        return false;
    }

    private IEnumerator FillBoardCo(){
        RefillBoard();
        yield return new WaitForSeconds(.5f);

        while(MatchesOnBoard()){
            yield return new WaitForSeconds(.5f);
            DestroyMatches();
        }
        //findMatches.currentMatches.Clear();
        currentDot = null;
        yield return new WaitForSeconds(.5f);
        currentState = GameState.move;

        if(!start)
        {
            // this line for changing the destruction number
            if(tempCheck>2)
            {
                fruitNumber = moneyMultiplier.instance.restLevel;
                tempCheck = 0;
            }
            tempCheck++;


            countOccurance();
            destroyChildRespawnAll(true);
            yield return new WaitForSeconds(1.5f);
            StartCoroutine(DecreaseRowCo(true));
        }

        ////start = false;
        Debug.Log("fill board coroutine");
        
    }

    public void buttonStuff()
    {
        start = true;
        StartCoroutine(destroyRealONe());
        for (int i = 0; i < moneyMultiplier.instance.AllButtons.Count; i++)
        {
            moneyMultiplier.instance.AllButtons[i].GetComponent<Button>().interactable = false;
        }
        //respawnButton.interactable = false;


        // subtracting bet value from credit value
        GameData.credit = GameData.getCredit();
        GameData.credit = GameData.credit - GameData.bet;
        GameData.setCredit(GameData.credit);
    }

    private bool checkDestructionStop()
    {
        for(int i=0; i<dotOccurance.Length; i++)
        {
            if(dotOccurance[i] >=fruitNumber)
            {
                return false;
            }
        }
        return true;
    }

    IEnumerator delayedOccuranceCount()
    {
        yield return new WaitForSeconds(0.5f);
        countOccurance();
    }

    public void onOffButtons()
    {
        buttonState = !buttonState;
        if (buttonState)
        {
            GameData.bet = 2.5f;
            GameData.setBet(GameData.bet);
            offInt();


            OnButton.gameObject.SetActive(false);
            OffButton.gameObject.SetActive(true);
        }
        else
        {

            GameData.bet = 2.0f;
            GameData.setBet(GameData.bet);
            onInt();

            OnButton.gameObject.SetActive(true);
            OffButton.gameObject.SetActive(false);
        }
    }

    void onInt()
    {
        moneyMultiplier.instance.AllButtons[2].GetComponent<Button>().interactable = true;
        moneyMultiplier.instance.AllButtons[3].GetComponent<Button>().interactable = true;
    }

    void offInt()
    {
        moneyMultiplier.instance.AllButtons[2].GetComponent<Button>().interactable = false;
        moneyMultiplier.instance.AllButtons[3].GetComponent<Button>().interactable = false;
    }
    
}
