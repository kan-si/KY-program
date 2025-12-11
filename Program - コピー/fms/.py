# suggest_parameter.py
import optuna
import sys
import pickle
import os

# 最適化対象のパラメータ範囲
WEIGHT1_MAX = 10
WEIGHT2_MAX = 10

# 保存ファイル
STUDY_FILE = 'study.pkl'

# study読み込み or 新規作成
if os.path.exists(STUDY_FILE):
    study = pickle.load(open(STUDY_FILE, 'rb'))
else:
    study = optuna.create_study(direction="minimize")

# 引数から処理を分岐
if len(sys.argv) == 1:
    # パラメータ提案モード
    trial = study.ask()
    searchNum1 = trial.suggest_int('searchNum1', 0, WEIGHT1_MAX)
    searchNum2 = trial.suggest_int('searchNum2', 0, WEIGHT2_MAX)

    # trialオブジェクト保存
    with open('last_trial.pkl', 'wb') as f:
        pickle.dump(trial, f)

    # C#に渡す
    print(f"{searchNum1},{searchNum2}")

else:
    # 評価値受け取りモード
    result = float(sys.argv[1])  # searchResultを受け取る
    with open('last_trial.pkl', 'rb') as f:
        trial = pickle.load(f)

    study.tell(trial, result)
    pickle.dump(study, open(STUDY_FILE, 'wb'))