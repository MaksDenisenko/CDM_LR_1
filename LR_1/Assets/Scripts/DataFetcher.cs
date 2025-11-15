using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public class DataFetcher : MonoBehaviour
{
    [Header("Настройки")]
    [SerializeField] private string url = "https://karasevv.com/test/mt_data.json";
    [SerializeField] private float checkInterval = 30f;
    [SerializeField] private bool autoStart = true;
    [SerializeField] private bool debugMode = true;

    private Coroutine fetchCoroutine;

    void Start()
    {
        if (autoStart)
        {
            StartFetching();
        }
    }

    public void StartFetching()
    {
        if (fetchCoroutine != null)
        {
            StopCoroutine(fetchCoroutine);
        }

        fetchCoroutine = StartCoroutine(FetchDataRoutine());
    }

    public void StopFetching()
    {
        if (fetchCoroutine != null)
        {
            StopCoroutine(fetchCoroutine);
            fetchCoroutine = null;
        }
    }

    private IEnumerator FetchDataRoutine()
    {
        while (true)
        {
            yield return StartCoroutine(FetchData());
            yield return new WaitForSeconds(checkInterval);
        }
    }

    private IEnumerator FetchData()
    {
        if (debugMode) Debug.Log("Начинаем загрузку данных CNC машины...");

        using (UnityWebRequest webRequest = UnityWebRequest.Get(url))
        {
            yield return webRequest.SendWebRequest();

            switch (webRequest.result)
            {
                case UnityWebRequest.Result.ConnectionError:
                case UnityWebRequest.Result.DataProcessingError:
                    Debug.LogError($"Ошибка при получении данных: {webRequest.error}");
                    break;

                case UnityWebRequest.Result.ProtocolError:
                    Debug.LogError($"HTTP ошибка: {webRequest.error}");
                    Debug.LogError($"Код ответа: {webRequest.responseCode}");
                    break;

                case UnityWebRequest.Result.Success:
                    if (debugMode) Debug.Log("Данные CNC машины успешно загружены");
                    ProcessJsonData(webRequest.downloadHandler.text);
                    break;
            }
        }
    }

    private void ProcessJsonData(string jsonData)
    {
        try
        {
            RootData rootData = JsonUtility.FromJson<RootData>(jsonData);

            if (rootData?.cnc_machine != null)
            {
                DisplayCNCData(rootData.cnc_machine);
            }
            else
            {
                Debug.LogWarning("Не удалось десериализовать данные CNC машины");
                if (debugMode) Debug.Log($"Сырой JSON: {jsonData}");
            }
        }
        catch (Exception e)
        {
            Debug.LogError($"Ошибка при обработке JSON: {e.Message}");
            if (debugMode) Debug.Log($"Сырой JSON: {jsonData}");
        }
    }

    private void DisplayCNCData(CNCMachineData cncData)
    {
        Debug.Log($"=== ДАННЫЕ CNC МАШИНЫ === Время: {DateTime.Now:HH:mm:ss}");
        Debug.Log($"Время данных: {cncData.timestamp}");
        Debug.Log($"");

        // Основная информация
        Debug.Log($"┌─ ОСНОВНАЯ ИНФОРМАЦИЯ");
        Debug.Log($"├─ ID машины: {cncData.machine_id}");
        Debug.Log($"├─ Модель: {cncData.model}");
        Debug.Log($"├─ Статус: {cncData.status}");
        Debug.Log($"└─ Время данных: {cncData.timestamp}");
        Debug.Log($"");

        // Оси
        Debug.Log($"┌─ ПОЗИЦИИ ОСЕЙ");
        Debug.Log($"├─ X: {cncData.axes.x.current_position} {cncData.axes.x.units} " +
                  $"(диапазон: {cncData.axes.x.min_position}-{cncData.axes.x.max_position})");
        Debug.Log($"├─ Y: {cncData.axes.y.current_position} {cncData.axes.y.units} " +
                  $"(диапазон: {cncData.axes.y.min_position}-{cncData.axes.y.max_position})");
        Debug.Log($"├─ Z: {cncData.axes.z.current_position} {cncData.axes.z.units} " +
                  $"(диапазон: {cncData.axes.z.min_position}-{cncData.axes.z.max_position})");
        Debug.Log($"├─ A: {cncData.axes.a.current_position} {cncData.axes.a.units} " +
                  $"(диапазон: {cncData.axes.a.min_position}-{cncData.axes.a.max_position})");
        Debug.Log($"└─ C: {cncData.axes.c.current_position} {cncData.axes.c.units} " +
                  $"(диапазон: {cncData.axes.c.min_position}-{cncData.axes.c.max_position})");
        Debug.Log($"");

        // Шпиндель
        Debug.Log($"┌─ ШПИНДЕЛЬ");
        Debug.Log($"├─ Скорость: {cncData.spindle.speed} {cncData.spindle.units}");
        Debug.Log($"└─ Позиция: {cncData.spindle.position}");
        Debug.Log($"");

        // Смена инструмента
        Debug.Log($"┌─ СМЕНА ИНСТРУМЕНТА");
        Debug.Log($"├─ Текущий инструмент: {cncData.tool_changer.current_tool}");
        Debug.Log($"└─ Позиция: {cncData.tool_changer.position}");
        Debug.Log($"");

        // Ноль заготовки
        Debug.Log($"┌─ НОЛЬ ЗАГОТОВКИ");
        Debug.Log($"├─ X: {cncData.workpiece_zero.x}");
        Debug.Log($"├─ Y: {cncData.workpiece_zero.y}");
        Debug.Log($"└─ Z: {cncData.workpiece_zero.z}");
        Debug.Log($"");

        Debug.Log("=== ВЫВОД ДАННЫХ ЗАВЕРШЕН ===\n");
    }

    // Метод для получения структурированных данных (если нужно использовать в других скриптах)
    public CNCMachineData GetCNCData()
    {
        // Этот метод можно использовать для получения данных в других скриптах
        return null; // Нужно будет реализовать кэширование данных
    }

    public void ManualFetch()
    {
        StartCoroutine(FetchData());
    }

    public void SetCheckInterval(float newInterval)
    {
        checkInterval = newInterval;

        if (fetchCoroutine != null)
        {
            StopFetching();
            StartFetching();
        }
    }

    void OnDestroy()
    {
        StopFetching();
    }
}