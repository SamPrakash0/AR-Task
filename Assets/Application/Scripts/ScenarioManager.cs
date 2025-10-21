using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ScenarioManager : MonoBehaviour
{
    public AudioSource _speaker; // play all task audio & popup audios
    [SerializeField] private int _currentTask; // current task id for ref
    private int _currentScenario;
    [SerializeField] private string _scenarioName; // for our ref find which Scenario is running
    [SerializeField] private string _currentTaskName; // for our ref find which task is running

    [SerializeField] private bool _onStart;
    public List<ScenarioData> _scenarios = new List<ScenarioData>();

    [Header("Subtitle")]
    public GameObject _subtitle;
    public TMP_Text _subtitle_text;

    [Header("Choose Mode")]
    public static bool UnGuided;
    public static bool Guided;
    // Start is called before the first frame update
    void Start()
    {
        if (_onStart)
        {
            // ChooseUnGuided();
            Invoke("StartApp", 3f);
        }
    }


    public void ChooseGuided()
    {
        UnGuided = false;
        Guided = true;
        Debug.Log("Choosing Guided Mode");
    }

    [ContextMenu("ChooseUnGuided")]
    public void ChooseUnGuided()
    {
        Guided = false;
        UnGuided = true;
        Debug.Log("Choosing UnGuided Mode");
        GetScenario("Unguided");

    }


    [ContextMenu("StartApp")]
    public void StartApp()
    {
        NextTask();
    }

    [ContextMenu("TestScenario")]
    public void TestScenario()
    {
        GetScenario("Testing Scenario");
    }


    public void GetScenario(string scenarioName)
    {
        _scenarioName = scenarioName;

        for (int i = 0; i < _scenarios.Count; i++)
        {
            if (_scenarioName == _scenarios[i]._scenarioName)
            {
                _currentScenario = i;
                _currentTask = 0;
                StartApp();
            }
        }
    }


    // this function call nexttask " we can use in events or other function to call nexttask "
    public void NextTask()
    {

        if (_currentTask != 0)
            _scenarios[_currentScenario]._procedures[_currentTask - 1]._resetTasks.Invoke();


        if (_scenarios[_currentScenario]._procedures[_currentTask]._skipUnGuided && UnGuided) // Skiping Current Step For UnGuided Mode 
        {
            Invoke("NextTask", .2f);
            IncreaseTaskId();
            //  return;
        }


        if (_scenarios[_currentScenario]._procedures[_currentTask]._skipGuided && Guided) // Skiping Current Step For Guided Mode 
        {
            Invoke("NextTask", .2f);
            IncreaseTaskId();
            // return ;
        }


        NextStep();
        IncreaseTaskId();
        // return;
    }

    void NextStep()
    {
        _scenarios[_currentScenario]._procedures[_currentTask]._tasks.Invoke();
        PlayAudio();
        ShowSubtitle();
    }

    void IncreaseTaskId()
    {
        _currentTaskName = _scenarios[_currentScenario]._procedures[_currentTask]._taskName; // showing current task name in scene
        _currentTask++;
    }


    // this also call nexttask but user need to give current step label.
    // "if the label was same it will run. it prevent call many steps".
    public void NextTask(string _label)
    {
        if (_scenarios[_currentScenario]._procedures[_currentTask]._label == _label)
        {
            NextTask();
        }
        else { return; }
    }


    public void NextTask(float _time)
    {
        Invoke("NextTask", _time);
    }


    // this is moustly use testing cause. user given taskid, that task will call.
    public void NextTask(int _taskid)
    {
        _scenarios[_currentScenario]._procedures[_currentTask - 1]._resetTasks.Invoke();
        _scenarios[_currentScenario]._procedures[_taskid]._tasks.Invoke();
        PlayAudio();
        ShowSubtitle();

        _currentTaskName = _scenarios[_currentScenario]._procedures[_currentTask]._taskName; // showing current task name in scene
        _currentTask = _taskid + 1;

    }

    // this function use to play current task audio
    void PlayAudio()
    {
        if (_scenarios[_currentScenario]._procedures[_currentTask]._voiceOver)
        {
            _speaker.clip = _scenarios[_currentScenario]._procedures[_currentTask]._voiceOver;
            _speaker?.Play();
        }
        else { return; }
    }

    // this will show current task popup.
    // "if current taks need popup, we should enable "enbPopup" in the task".


    void ShowSubtitle()
    {
        _subtitle.SetActive(false);

        var _curTask = _scenarios[_currentScenario]._procedures[_currentTask];

        if (_curTask._subtitle)
        {
            _subtitle.SetActive(true);
            _subtitle_text.text = _curTask._subtitleText;
        }
        else
        {
            _subtitle.SetActive(false);
            return;
        }
    }


    public void LoadScene(string _sceneName)
    {
        SceneManager.LoadScene(_sceneName);
    }
}
