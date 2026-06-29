using System;
using System.IO;
using System.Text;
using System.Threading;
using _Project.Code.ApplicationContracts;
using _Project.Code.DataProviders.Interfaces;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using UnityEngine;

namespace _Project.Code.DataProviders.Storage
{
    public class FileStorage : IDataStorage
    {
        private readonly object _syncRoot = new();

        private string RootPath => Path.Combine(Application.persistentDataPath, StorageConstants.FolderName);
        private string FilePath => Path.Combine(RootPath, StorageConstants.CalculatorStateFileName);

        public UniTask<AppState> LoadState(CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            try
            {
                var filePath = FilePath;
                AppState result;

                lock (_syncRoot)
                {
                    result = LoadStateInternal(filePath);
                }

                cancellationToken.ThrowIfCancellationRequested();

                return UniTask.FromResult(result ?? new AppState());
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (IOException ex)
            {
                Debug.LogError($"[FileStorage] LoadState I/O failure: {ex}");
                return UniTask.FromResult(new AppState());
            }
            catch (UnauthorizedAccessException ex)
            {
                Debug.LogError($"[FileStorage] LoadState access failure: {ex}");
                return UniTask.FromResult(new AppState());
            }
            catch (Exception ex)
            {
                Debug.LogError($"[FileStorage] LoadState unexpected failure: {ex}");
                return UniTask.FromResult(new AppState());
            }
        }

        public UniTask SaveState(AppState state, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            try
            {
                var filePath = FilePath;

                lock (_syncRoot)
                {
                    SaveStateInternal(filePath, state);
                }

                cancellationToken.ThrowIfCancellationRequested();
                return UniTask.CompletedTask;
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                Debug.LogError($"[FileStorage] SaveState failed: {ex}");
                throw;
            }
        }

        public bool SaveStateImmediate(AppState state)
        {
            try
            {
                var filePath = FilePath;

                lock (_syncRoot)
                    SaveStateInternal(filePath, state);

                return true;
            }
            catch (Exception ex)
            {
                Debug.LogError($"[FileStorage] SaveStateImmediate failed: {ex}");
                return false;
            }
        }

        private AppState LoadStateInternal(string filePath)
        {
            if (!File.Exists(filePath))
            {
                return new AppState();
            }

            try
            {
                return ReadJsonFile(filePath) ?? new AppState();
            }
            catch (JsonException ex)
            {
                Debug.LogError($"[FileStorage] LoadState corrupted JSON: {ex}");
                MoveCorruptedFile(filePath);
                return new AppState();
            }
        }

        private static AppState ReadJsonFile(string filePath)
        {
            var json = File.ReadAllText(filePath, Encoding.UTF8);
            return JsonConvert.DeserializeObject<AppState>(json);
        }

        private static void SaveStateInternal(string filePath, AppState state)
        {
            var directory = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            var json = JsonConvert.SerializeObject(state, Formatting.None);
            WriteFileAtomic(filePath, json);
        }

        private void MoveCorruptedFile(string filePath)
        {
            if (!File.Exists(filePath))
            {
                return;
            }

            try
            {
                var directory = Path.GetDirectoryName(filePath);
                var fileName = Path.GetFileNameWithoutExtension(filePath);
                var corruptedName = $"{fileName}.corrupted_{DateTime.UtcNow:yyyyMMdd_HHmmss_fffffff}.json";
                var corruptedPath = Path.Combine(directory ?? string.Empty, corruptedName);
                File.Move(filePath, corruptedPath);
            }
            catch (Exception ex)
            {
                Debug.LogError($"[FileStorage] Failed to move corrupted state file: {ex}");
            }
        }

        private static void WriteFileAtomic(string path, string data)
        {
            var directory = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            var fileId = Guid.NewGuid().ToString("N");
            var tempPath = $"{path}.{fileId}.tmp";
            var backupPath = $"{path}.{fileId}.bak";

            try
            {
                File.WriteAllText(tempPath, data, new UTF8Encoding(false));

                if (File.Exists(path))
                {
                    try
                    {
                        File.Replace(tempPath, path, backupPath, true);
                        TryDeleteFile(backupPath);
                    }
                    catch (Exception) when (File.Exists(tempPath))
                    {
                        ReplaceFileWithBackup(path, tempPath, backupPath);
                    }

                    return;
                }

                File.Move(tempPath, path);
            }
            finally
            {
                TryDeleteFile(tempPath);
            }
        }

        private static void ReplaceFileWithBackup(string path, string tempPath, string backupPath)
        {
            var hasBackup = false;

            if (File.Exists(path))
            {
                File.Move(path, backupPath);
                hasBackup = true;
            }

            try
            {
                File.Move(tempPath, path);

                if (hasBackup)
                {
                    TryDeleteFile(backupPath);
                }
            }
            catch
            {
                if (!File.Exists(path) && hasBackup && File.Exists(backupPath))
                {
                    File.Move(backupPath, path);
                }

                throw;
            }
        }

        private static void TryDeleteFile(string path)
        {
            if (string.IsNullOrEmpty(path) || !File.Exists(path))
            {
                return;
            }

            try
            {
                File.Delete(path);
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[FileStorage] Failed to delete temporary file '{path}': {ex}");
            }
        }
    }
}
