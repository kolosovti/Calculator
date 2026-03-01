using System;
using System.Collections.Generic;
using System.IO;
using Calculator.Core.Domain;
using Calculator.Core.Ports;
using UnityEngine;

namespace Calculator.Infrastructure
{

public sealed class FileCalculatorStateStorage : ICalculatorStateStorage
{
    private const string DefaultFileName = "calculator_state.json";

    private readonly string filePath;

    public FileCalculatorStateStorage(string customFilePath = null)
    {
        filePath = string.IsNullOrWhiteSpace(customFilePath)
            ? Path.Combine(Application.persistentDataPath, DefaultFileName)
            : customFilePath;
    }

    public CalculatorState Load()
    {
        if (!File.Exists(filePath))
        {
            return new CalculatorState();
        }

        try
        {
            string json = File.ReadAllText(filePath);

            if (string.IsNullOrWhiteSpace(json))
            {
                return new CalculatorState();
            }

            CalculatorStateDto dto = JsonUtility.FromJson<CalculatorStateDto>(json);

            if (dto == null)
            {
                return new CalculatorState();
            }

            List<HistoryEntry> historyEntries = new List<HistoryEntry>();

            if (dto.history != null)
            {
                foreach (HistoryEntryDto historyDto in dto.history)
                {
                    if (historyDto == null)
                    {
                        continue;
                    }

                    DateTime createdAtUtc;

                    try
                    {
                        createdAtUtc = new DateTime(historyDto.createdAtUtcTicks, DateTimeKind.Utc);
                    }
                    catch
                    {
                        createdAtUtc = DateTime.UtcNow;
                    }

                    historyEntries.Add(new HistoryEntry(
                        historyDto.expression,
                        historyDto.output,
                        historyDto.isError,
                        createdAtUtc));
                }
            }

            return new CalculatorState(dto.currentInput, historyEntries);
        }
        catch (Exception exception)
        {
            Debug.LogWarning($"Failed to load calculator state: {exception.Message}");
            return new CalculatorState();
        }
    }

    public void Save(CalculatorState state)
    {
        if (state == null)
        {
            return;
        }

        try
        {
            string directory = Path.GetDirectoryName(filePath);

            if (!string.IsNullOrWhiteSpace(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            CalculatorStateDto dto = new CalculatorStateDto
            {
                currentInput = state.CurrentInput,
                history = new List<HistoryEntryDto>()
            };

            foreach (HistoryEntry entry in state.History)
            {
                dto.history.Add(new HistoryEntryDto
                {
                    expression = entry.Expression,
                    output = entry.Output,
                    isError = entry.IsError,
                    createdAtUtcTicks = entry.CreatedAtUtc.Ticks
                });
            }

            string json = JsonUtility.ToJson(dto, true);
            File.WriteAllText(filePath, json);
        }
        catch (Exception exception)
        {
            Debug.LogWarning($"Failed to save calculator state: {exception.Message}");
        }
    }

    [Serializable]
    private sealed class CalculatorStateDto
    {
        public string currentInput = string.Empty;
        public List<HistoryEntryDto> history = new List<HistoryEntryDto>();
    }

    [Serializable]
    private sealed class HistoryEntryDto
    {
        public string expression = string.Empty;
        public string output = string.Empty;
        public bool isError;
        public long createdAtUtcTicks;
    }
}

}
