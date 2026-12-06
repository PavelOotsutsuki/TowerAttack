using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using Servers.DTO;
using Tools;
using Tools.Loads;
using UnityEngine;
using UnityEngine.Networking;

namespace Servers
{
    public class DBRoot : TowerAttackDisposableClass
    {
        private const string RootUri = "https://localhost:7206/api/Players";
        // private const string WarehouseUri = "https://localhost:7206";

        private const string CreateUser_UriFeature = "CreateUser";
        private const string GetMainMenuUserData_UriFeature = "GetMainMenuUserData";
        private const string LogInUser_UriFeature = "LogInUser";
        private const string StartFightWithBot_UriFeature = "StartFightWithBot";
        private const string FinishFightWithBot_UriFeature = "FinishFightWithBot";
        private const string GetLastAddedExp_UriFeature = "GetLastAddedExp";
        private const string WriteFightProcessAction_UriFeature = "WriteFightProcessAction";
        private const string WriteFightProcessActionBatch_UriFeature = "WriteFightProcessActionBatch";
        private const string GetStartCardSoundsUrls_UriFeature = "GetStartCardSoundsUrls";
        private const string GetFightCardsData_UriFeature = "GetFightCardsData";

        private const string CreateUser_Uri = RootUri + "/" + CreateUser_UriFeature;
        private const string GetMainMenuUserData_Uri = RootUri + "/" + GetMainMenuUserData_UriFeature;
        private const string LogInUser_Uri = RootUri + "/" + LogInUser_UriFeature;
        private const string StartFightWithBot_Uri = RootUri + "/" + StartFightWithBot_UriFeature;
        private const string FinishFightWithBot_Uri = RootUri + "/" + FinishFightWithBot_UriFeature;
        private const string GetLastAddedExp_Uri = RootUri + "/" + GetLastAddedExp_UriFeature;
        private const string WriteFightProcessAction_Uri = RootUri + "/" + WriteFightProcessAction_UriFeature;
        private const string WriteFightProcessActionBatch_Uri = RootUri + "/" + WriteFightProcessActionBatch_UriFeature;
        private const string GetStartCardSoundsUrls_Uri = RootUri + "/" + GetStartCardSoundsUrls_UriFeature;
        private const string GetFightCardsData_Uri = RootUri + "/" + GetFightCardsData_UriFeature;

        private LoadRoot _loadRoot; // readonly

        private Guid _currentIdUser;
        private DateTime? _lastLogInDate;
        private Guid _currentEnemyIdUser;

        private Guid _currentIdFight;

        public DBRoot(LoadRoot loadRoot)
        {
            _loadRoot = loadRoot;
            _currentIdUser = Guid.Empty;
            _lastLogInDate = null;
            _currentIdFight = Guid.Empty;
            _currentEnemyIdUser = Guid.Empty;
        }

        protected override void OnDispose()
        {
            _loadRoot = null;
            
            base.OnDispose();
        }

        public async UniTask CreateUser(string name, string password, CancellationToken token)
        {
            CheckThis();
            //CreateUserDTO user = new CreateUserDTO()
            //{
            //    //id = 7,
            //    username = name,
            //    password = password
            //    //score = 0,
            //    //level = 1,
            //    //lastLogin = DateTime.Now.ToString()
            //};

            //string currentUri = $"{CreateUserUri}?name={name}&password={password}";
            string currentUri = $"{CreateUser_Uri}";
            //UnityWebRequest.Post()
            WWWForm WWWForm = new WWWForm();
            WWWForm.AddField("name", name);
            WWWForm.AddField("password", password);

            using (UnityWebRequest request = UnityWebRequest.Post(currentUri, WWWForm))
            {
                try
                {
                    request.certificateHandler = new BypassCertificate();
                    await request.SendWebRequest().ToUniTask(cancellationToken: token);

                    //string userJson = JsonUtility.ToJson(user);
                    //Debug.Log(userJson);
                    //UnityWebRequest.Post()
                    //using (UnityWebRequest request = new UnityWebRequest(CreateUserUri, "POST"))
                    //{
                    //    byte[] bodyRaw = Encoding.UTF8.GetBytes(userJson);

                    //    request.uploadHandler = new UploadHandlerRaw(bodyRaw);
                    //    request.downloadHandler = new DownloadHandlerBuffer();
                    //    request.SetRequestHeader("Content-Type", "application/json");
                    //    request.certificateHandler = new BypassCertificate();

                    //    await request.SendWebRequest().ToUniTask(cancellationToken: token);

                    if (request.result == UnityWebRequest.Result.Success)
                    {
                        Debug.Log(request.downloadHandler.text);
                        //TestDTO data = JsonUtility.FromJson<TestDTO>(request.downloadHandler.text);
                        //Debug.Log(data.id);
                        //Debug.Log(data.name);
                        //Debug.Log(data.score);
                        //string arrayDTO = "{\"items\":" + request.downloadHandler.text + "}";
                        //Debug.Log(arrayDTO);
                        //UserDTOWrapper data = JsonUtility.FromJson<UserDTOWrapper>(arrayDTO);
                        //UserDTO userDTO = new UserDTO()
                        //{
                        //    Id = data.items[0].Id,
                        //    Username = data.items[0].Username,
                        //    Score = data.items[0].Score,
                        //    Level = data.items[0].Level,
                        //    LastLogin = data.items[0].LastLogin
                        //};
                        //GetUserDTO userDTO = await GetUserData(token);
                        CreateUserDTO createUserDTO = JsonUtility.FromJson<CreateUserDTO>(request.downloadHandler.text);
                        string notice = createUserDTO.notice;
                        _currentIdUser = Guid.Parse(createUserDTO.id_user);
                        _lastLogInDate = DateTime.Now;

                        if (string.IsNullOrWhiteSpace(notice) == false)
                            Debug.Log(notice);

                        //_currentIdUser = Guid.Parse(request.downloadHandler.text.Trim('"'));
                        //_lastLogInDate = DateTime.Now;
                        //GetUserDTO userDTO = await GetUserData(token);

                        Debug.Log(_currentIdUser);
                        //return userDTO;
                    }
                    else
                    {
                        Debug.LogError(request.error);
                        throw new Exception(request.downloadHandler.text);
                    }
                }
                catch
                {
                    Debug.LogError("CreateUser: " + request.error + " " + request.downloadHandler.text);
                    throw new Exception(request.downloadHandler.text);
                }
            }
        }

        public async UniTask LogInUser(string name, string password, CancellationToken token)
        {
            CheckThis();

            //CreateUserDTO user = new CreateUserDTO()
            //{
            //    //id = 7,
            //    username = name,
            //    password = password
            //    //score = 0,
            //    //level = 1,
            //    //lastLogin = DateTime.Now.ToString()
            //};

            //string currentUri = $"{CreateUserUri}?name={name}&password={password}";
            string currentUri = $"{LogInUser_Uri}";
            //UnityWebRequest.Post()
            WWWForm WWWForm = new WWWForm();
            WWWForm.AddField("name", name);
            WWWForm.AddField("password", password);

            using (UnityWebRequest request = new UnityWebRequest(currentUri, "PATCH"))
            {
                try
                {
                    request.downloadHandler = new DownloadHandlerBuffer();
                    request.uploadHandler = new UploadHandlerRaw(WWWForm.data);

                    foreach (KeyValuePair<string, string> header in WWWForm.headers)
                        request.SetRequestHeader(header.Key, header.Value);

                    request.certificateHandler = new BypassCertificate();
                    await request.SendWebRequest().ToUniTask(cancellationToken: token);

                    //string userJson = JsonUtility.ToJson(user);
                    //Debug.Log(userJson);
                    //UnityWebRequest.Post()
                    //using (UnityWebRequest request = new UnityWebRequest(CreateUserUri, "POST"))
                    //{
                    //    byte[] bodyRaw = Encoding.UTF8.GetBytes(userJson);

                    //    request.uploadHandler = new UploadHandlerRaw(bodyRaw);
                    //    request.downloadHandler = new DownloadHandlerBuffer();
                    //    request.SetRequestHeader("Content-Type", "application/json");
                    //    request.certificateHandler = new BypassCertificate();

                    //    await request.SendWebRequest().ToUniTask(cancellationToken: token);

                    if (request.result == UnityWebRequest.Result.Success)
                    {
                        Debug.Log(request.downloadHandler.text);
                        //TestDTO data = JsonUtility.FromJson<TestDTO>(request.downloadHandler.text);
                        //Debug.Log(data.id);
                        //Debug.Log(data.name);
                        //Debug.Log(data.score);
                        //string arrayDTO = "{\"items\":" + request.downloadHandler.text + "}";
                        //Debug.Log(arrayDTO);
                        //UserDTOWrapper data = JsonUtility.FromJson<UserDTOWrapper>(arrayDTO);
                        //UserDTO userDTO = new UserDTO()
                        //{
                        //    Id = data.items[0].Id,
                        //    Username = data.items[0].Username,
                        //    Score = data.items[0].Score,
                        //    Level = data.items[0].Level,
                        //    LastLogin = data.items[0].LastLogin
                        //};
                        //_currentIdUser = Guid.Parse(request.downloadHandler.text);
                        //GetUserDTO userDTO = await GetUserData(token);
                        LogInDTO logInDTO = JsonUtility.FromJson<LogInDTO>(request.downloadHandler.text);
                        _currentIdUser = Guid.Parse(logInDTO.id_User);
                        _lastLogInDate = Convert.ToDateTime(logInDTO.dte_last_login);

                        Debug.Log($"Id_User: {_currentIdUser}");
                    }
                    else
                    {
                        Debug.LogError(request.error);
                        throw new Exception(request.downloadHandler.text);
                    }
                }
                catch (Exception ex)
                {
                    Debug.Log("LogInUser -> выполнение CATCH");
                    throw new Exception(request.downloadHandler.text);
                }

            }
        }


        //private async UniTaskVoid GetUserID(string name, string password, CancellationToken token)
        //{
        //    try
        //    {
        //        string currentUri = $"{GetUserIDUri}?name={name}&password={password}";

        //        using (UnityWebRequest request = UnityWebRequest.Get(currentUri))
        //        {
        //            request.certificateHandler = new BypassCertificate();
        //            await request.SendWebRequest().ToUniTask(cancellationToken: token);

        //            if (request.result == UnityWebRequest.Result.Success)
        //            {
        //                Debug.Log(request.downloadHandler.text);
        //                //TestDTO data = JsonUtility.FromJson<TestDTO>(request.downloadHandler.text);
        //                //Debug.Log(data.id);
        //                //Debug.Log(data.name);
        //                //Debug.Log(data.score);


        //                //string arrayDTO = "{\"items\":" + request.downloadHandler.text + "}";
        //                //Debug.Log(arrayDTO);
        //                //UserDTOWrapper data = JsonUtility.FromJson<UserDTOWrapper>(arrayDTO);
        //                //GetUserDTO userDTO = JsonUtility.FromJson<GetUserDTO>(request.downloadHandler.text);
        //                _currentIdUser = Guid.Parse(request.downloadHandler.text);
        //                //UserDTO userDTO = new UserDTO()
        //                //{
        //                //    Id = data.items[0].Id,
        //                //    Username = data.items[0].Username,
        //                //    Score = data.items[0].Score,
        //                //    Level = data.items[0].Level,
        //                //    LastLogin = data.items[0].LastLogin
        //                //};

        //                Debug.Log(_currentIdUser);
        //                //return _currentIdUser;
        //            }
        //            else
        //            {
        //                Debug.LogError(request.error);
        //                throw new Exception();
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Debug.LogError($"Ошибка {nameof(DBRoot)}-->{nameof(GetUserID)}: {ex.Message}");
        //        //return Guid.Empty;
        //    }
        //}

        public async UniTask<GetMainMenuUserDataDTO> GetMainMenuUserData(CancellationToken token)
        {
            CheckThis();

            try
            {
                Guid id = _currentIdUser;

                string currentUri = $"{GetMainMenuUserData_Uri}?id={id}";

                using (UnityWebRequest request = UnityWebRequest.Get(currentUri))
                {
                    request.certificateHandler = new BypassCertificate();
                    await request.SendWebRequest().ToUniTask(cancellationToken: token);

                    if (request.result == UnityWebRequest.Result.Success)
                    {
                        Debug.Log(request.downloadHandler.text);
                        //TestDTO data = JsonUtility.FromJson<TestDTO>(request.downloadHandler.text);
                        //Debug.Log(data.id);
                        //Debug.Log(data.name);
                        //Debug.Log(data.score);


                        //string arrayDTO = "{\"items\":" + request.downloadHandler.text + "}";
                        //Debug.Log(arrayDTO);
                        //UserDTOWrapper data = JsonUtility.FromJson<UserDTOWrapper>(arrayDTO);
                        GetMainMenuUserDataDTO userDTO = JsonUtility.FromJson<GetMainMenuUserDataDTO>(request.downloadHandler.text);
                        //Guid userDTO = Guid.Parse(request.downloadHandler.text);
                        //UserDTO userDTO = new UserDTO()
                        //{
                        //    Id = data.items[0].Id,
                        //    Username = data.items[0].Username,
                        //    Score = data.items[0].Score,
                        //    Level = data.items[0].Level,
                        //    LastLogin = data.items[0].LastLogin
                        //};

                        Debug.Log(userDTO.username);
                        return userDTO;
                    }
                    else
                    {
                        Debug.LogError(request.error);
                        throw new Exception();
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.LogError($"Ошибка {nameof(DBRoot)}-->{nameof(GetMainMenuUserData)}: {ex.Message}");
                return null;
            }
        }

        public async UniTask StartFightWithBot(int id_mode, CancellationToken token)
        {
            CheckThis();

            //LoadSession loadSession = new LoadSession();

            try
            {
                //_loadRoot.AddSession(loadSession);
                string currentUri = $"{StartFightWithBot_Uri}";
                Guid id_User = _currentIdUser;

                if (id_User == Guid.Empty)
                {
                    Debug.LogError("Невозможно начать матч резарегестрированному пользователю!");
                    return;
                }

                WWWForm WWWForm = new WWWForm();
                WWWForm.AddField("id_User", id_User.ToString());
                WWWForm.AddField("id_Mode", id_mode);

                using (UnityWebRequest request = UnityWebRequest.Post(currentUri, WWWForm))
                {
                    request.certificateHandler = new BypassCertificate();
                    await request.SendWebRequest().ToUniTask(cancellationToken: token);

                    if (request.result == UnityWebRequest.Result.Success)
                    {
                        Debug.Log(request.downloadHandler.text);
                        StartFightWithBotDTO startFightWithBotDTO = JsonUtility.FromJson<StartFightWithBotDTO>(request.downloadHandler.text);


                        //_currentIdFight = Guid.Parse(request.downloadHandler.text.Trim('"'));
                        _currentIdFight = Guid.Parse(startFightWithBotDTO.id_fight);
                        _currentEnemyIdUser = Guid.Parse(startFightWithBotDTO.id_bot);

                        Debug.Log($"_currentIdFight: {_currentIdFight}");
                        Debug.Log($"_currentEnemyIdUser: {_currentEnemyIdUser}");
                    }
                    else
                    {
                        Debug.LogError(request.error);
                        throw new Exception();
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.LogError($"Ошибка {nameof(DBRoot)}-->{nameof(StartFightWithBot)}: {ex.Message}");
            }
            finally
            {
                //loadSession.Complete();
            }
        }

        public async UniTask FinishFightWithBot(bool? isYouWinner, int logCounter, CancellationToken token)
        {
            CheckThis();

            string currentUri = $"{FinishFightWithBot_Uri}";
            Guid id_Fight = _currentIdFight;
            Guid id_winner;

            if (isYouWinner == null)
            {
                id_winner = Guid.Empty;
            }
            else
            {
                id_winner = isYouWinner.Value ? _currentIdUser : _currentEnemyIdUser;
            }

            //if (id_Fight == Guid.Empty)
            //{
            //    Debug.LogError("Невозможно закончить матч пустому бою!");
            //    return;
            //}

            if (_currentIdUser == Guid.Empty || _currentEnemyIdUser == Guid.Empty)
            {
                Debug.LogError("Невозможно закончить матч пустому игроку!");
                return;
            }

            WWWForm WWWForm = new WWWForm();
            WWWForm.AddField("id_Fight", id_Fight.ToString());
            WWWForm.AddField("id_winner", id_winner.ToString());
            WWWForm.AddField("logCounter", logCounter);

            using (UnityWebRequest request = UnityWebRequest.Post(currentUri, WWWForm))
            {
                request.certificateHandler = new BypassCertificate();
                await request.SendWebRequest().ToUniTask(cancellationToken: token);

                //if (request.result == UnityWebRequest.Result.Success)
                //{
                //    _currentIdFight = Guid.Empty;
                //    _currentEnemyIdUser = Guid.Empty;
                //}
                //else
                //{
                //    Debug.LogError(request.error);
                //    throw new Exception();
                //}
            }
        }

        public async UniTask WriteFightProcessAction(int logCounter, int turnNumber, bool? isPlayersAction, string action_target, string action_type, string action_subtype,
            CancellationToken token)
        {
            CheckThis();

            try
            {
                //Debug.Log("Логируем событие!");
                string currentUri = WriteFightProcessAction_Uri;

                Guid? person_id = null;

                if (isPlayersAction.HasValue)
                    person_id = isPlayersAction.Value == true ? _currentIdUser : _currentEnemyIdUser;

                WWWForm WWWForm = new WWWForm();
                WWWForm.AddField("counter", logCounter.ToString());
                WWWForm.AddField("id_Fight", _currentIdFight.ToString());
                WWWForm.AddField("turn", turnNumber.ToString());
                WWWForm.AddField("person_id", person_id?.ToString() ?? "");
                WWWForm.AddField("action_target", action_target?.ToString() ?? "");
                WWWForm.AddField("action_type", action_type?.ToString() ?? "");
                WWWForm.AddField("action_subtype", action_subtype?.ToString() ?? "");

                using (UnityWebRequest request = UnityWebRequest.Post(currentUri, WWWForm))
                {
                    request.certificateHandler = new BypassCertificate();
                    await request.SendWebRequest().ToUniTask(cancellationToken: token);

                    //if (request.result == UnityWebRequest.Result.Success)
                    //{
                    //    _currentIdFight = Guid.Empty;
                    //    _currentEnemyIdUser = Guid.Empty;
                    //}
                    //else
                    //{
                    //    Debug.LogError(request.error);
                    //    throw new Exception();
                    //}
                }

            }
            catch (Exception ex)
            {
                Debug.LogError($"Ошибка {nameof(DBRoot)}-->{nameof(WriteFightProcessAction)}: {ex.Message}");
                return;
            }
        }

        public async UniTask WriteFightProcessActionBatch(List<FightProcessDBActionData> batchList, CancellationToken token)
        {
            CheckThis();

            try
            {
                List<FightProcessDBActionDTO> dtoBatchList = new List<FightProcessDBActionDTO>();

                foreach (FightProcessDBActionData fightProcessDBActionData in batchList)
                {
                    dtoBatchList.Add(new FightProcessDBActionDTO()
                    {
                        counter = fightProcessDBActionData.Counter.ToString(),
                        id_fight = _currentIdFight.ToString(),
                        turn = fightProcessDBActionData.TurnNumber.ToString(),
                        person_id = fightProcessDBActionData.IsPlayersAction == null ? Guid.Empty.ToString()
                        : fightProcessDBActionData.IsPlayersAction.Value == true ? _currentIdUser.ToString()
                        : _currentEnemyIdUser.ToString(),
                        action_target = fightProcessDBActionData.Action_target,
                        action_type = fightProcessDBActionData.Action_type,
                        action_subtype = fightProcessDBActionData.Action_subtype
                    });
                }

                FightProcessDBActionBatchDTO fightProcessDBActionBatchDTO = new FightProcessDBActionBatchDTO() { batchList = dtoBatchList };

                string currentUri = WriteFightProcessActionBatch_Uri;
                // string batchList_JSON = JsonSerializer.Serialize(fightProcessDBActionBatchDTO.batchList);
                string batchList_JSON = JsonUtility.ToJson(fightProcessDBActionBatchDTO);

                // Debug.Log($"batchList_JSON: {batchList_JSON}");

                WWWForm WWWForm = new WWWForm();
                WWWForm.AddField("batchList_JSON", batchList_JSON);
                // WWWForm.AddField("id_Fight", _currentIdFight.ToString());
                // WWWForm.AddField("turn", turnNumber.ToString());
                // WWWForm.AddField("person_id", person_id?.ToString() ?? "");
                // WWWForm.AddField("action_target", action_target?.ToString() ?? "");
                // WWWForm.AddField("action_type", action_type?.ToString() ?? "");
                // WWWForm.AddField("action_subtype", action_subtype?.ToString() ?? "");

                using (UnityWebRequest request = UnityWebRequest.Post(currentUri, WWWForm))
                {
                    request.certificateHandler = new BypassCertificate();
                    await request.SendWebRequest().ToUniTask(cancellationToken: token);

                    //if (request.result == UnityWebRequest.Result.Success)
                    //{
                    //    _currentIdFight = Guid.Empty;
                    //    _currentEnemyIdUser = Guid.Empty;
                    //}
                    //else
                    //{
                    //    Debug.LogError(request.error);
                    //    throw new Exception();
                    //}
                }
            }
            catch (Exception ex)
            {
                Debug.LogError($"Ошибка {nameof(DBRoot)}-->{nameof(WriteFightProcessActionBatch)}: {ex.Message}");
                return;
            }
        }

        public async UniTask<int> GetLastAddedExp(CancellationToken token)
        {
            CheckThis();

            try
            {
                Guid id_user = _currentIdUser;
                Guid id_fight = _currentIdFight;

                //_currentEnemyIdUser = Guid.Empty;
                //_currentIdFight = Guid.Empty;

                string currentUri = $"{GetLastAddedExp_Uri}?id_user={id_user}&id_fight={id_fight}";

                using (UnityWebRequest request = UnityWebRequest.Get(currentUri))
                {
                    request.certificateHandler = new BypassCertificate();
                    await request.SendWebRequest().ToUniTask(cancellationToken: token);

                    if (request.result == UnityWebRequest.Result.Success)
                    {
                        Debug.Log(request.downloadHandler.text);

                        int result = Convert.ToInt32(request.downloadHandler.text);

                        return result;
                    }
                    else
                    {
                        Debug.LogError(request.error);
                        throw new Exception();
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.LogError($"Ошибка {nameof(DBRoot)}-->{nameof(GetMainMenuUserData)}: {ex.Message}");
                return -1;
            }
        }

        public async UniTask<StringIntPair[]> GetStartCardSoundsUrls(CancellationToken token)
        {
            CheckThis();

            try
            {
                // Guid id_user = _currentIdUser;
                // Guid id_fight = _currentIdFight;

                //_currentEnemyIdUser = Guid.Empty;
                //_currentIdFight = Guid.Empty;

                string currentUri = $"{GetStartCardSoundsUrls_Uri}";

                using (UnityWebRequest request = UnityWebRequest.Get(currentUri))
                {
                    request.certificateHandler = new BypassCertificate();
                    await request.SendWebRequest().ToUniTask(cancellationToken: token);

                    if (request.result == UnityWebRequest.Result.Success)
                    {
                        Debug.Log(request.downloadHandler.text);

                        string jsonRequestResult = request.downloadHandler.text;
                        StringIntPairListWrapper wrapper = JsonUtility.FromJson<StringIntPairListWrapper>(jsonRequestResult);
                        StringIntPair[] dbData = wrapper.items;
                        // StringIntPair[] realData = new StringIntPair[dbData.Length];
                        // string newUrl;

                        // for (int i = 0; i < dbData.Length; i++)
                        // {
                        //     newUrl = WarehouseUri + "/currentCards/" + dbData[i].key + "/";
                        //     realData[i] = new StringIntPair() {key = newUrl, value =  dbData[i].value};
                        // }

                        // return realData;
                        return dbData;
                    }
                    else
                    {
                        Debug.LogError(request.error);
                        throw new Exception();
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.LogError($"Ошибка {nameof(DBRoot)}-->{nameof(GetStartCardSoundsUrls)}: {ex.Message}");
                return null;
            }
        }

        public async UniTask<GetFightCardsDataDTO[]> GetFightCardsData(CancellationToken token)
        {
            CheckThis();

            try
            {
                Guid id_fight = _currentIdFight;
                string language = "RU";

                string currentUri = $"{GetFightCardsData_Uri}?id_fight={id_fight}&language={language}";

                using (UnityWebRequest request = UnityWebRequest.Get(currentUri))
                {
                    request.certificateHandler = new BypassCertificate();
                    await request.SendWebRequest().ToUniTask(cancellationToken: token);

                    if (request.result == UnityWebRequest.Result.Success)
                    {
                        Debug.Log(request.downloadHandler.text);

                        string jsonRequestResult = request.downloadHandler.text;
                        GetFightCardsDataDTOWrapper wrapper = JsonUtility.FromJson<GetFightCardsDataDTOWrapper>(jsonRequestResult);
                        GetFightCardsDataDTO[] dbData = wrapper.items;

                        return dbData;
                    }
                    else
                    {
                        Debug.LogError(request.error);
                        throw new Exception();
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.LogError($"Ошибка {nameof(DBRoot)}-->{nameof(GetStartCardSoundsUrls)}: {ex.Message}");
                return null;
            }
        }

        private string NormalizeString(string str)
        {
            return str.Trim() == "" ? null : str;
        }
    }
}
