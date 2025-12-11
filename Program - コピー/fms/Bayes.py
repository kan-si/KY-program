import optuna
import sys
import pickle
import os

optuna.logging.set_verbosity(optuna.logging.WARNING)

args = sys.argv
script_dir = os.path.dirname(os.path.abspath(__file__))
STUDY_FILE = os.path.join(script_dir, 'study.pkl')
LAST_TRIAL_FILE = os.path.join(script_dir, 'last_trial.pkl')

# ----------------------------
# ユーティリティ関数
# ----------------------------
def parse_bounds(args_from_sys_argv):
    bounds = []
    # args_from_sys_argv[0] はスクリプト名なので無視する
    param_args = args_from_sys_argv[1:]
    if not param_args:
        raise ValueError("パラメータ範囲が指定されていません。")
    if len(param_args) % 2 != 0:
        raise ValueError("パラメータ範囲の指定は (min, max) のペア（偶数個）でなければなりません。")
    for i in range(0, len(param_args), 2):
        try:
            min_val = float(param_args[i])
            max_val = float(param_args[i + 1])
        except ValueError:
            raise ValueError(f"パラメータ範囲の値 '{param_args[i]}' または '{param_args[i+1]}' をfloatに変換できません。")
        if min_val > max_val:
            raise ValueError(f"パラメータ範囲でmin ({min_val}) がmax ({max_val}) より大きいです。")
        bounds.append((min_val, max_val))
    return bounds

# ----------------------------
# study 読み込み or 作成関数
# ----------------------------
def load_or_create_study():
    if os.path.exists(STUDY_FILE):
        with open(STUDY_FILE, 'rb') as f:
            study_obj = pickle.load(f)
    else:
        study_obj = optuna.create_study(direction="minimize")
    return study_obj

# ----------------------------
# メイン処理
# ----------------------------
num_actual_args = len(args) - 1 # スクリプト名を除いた実際の引数の数

if num_actual_args >= 2 and num_actual_args % 2 == 0: # 提案モード
    study = load_or_create_study()
    try:
        bounds = parse_bounds(args)
    except ValueError as e:
        print(f"Error parsing bounds: {e}", file=sys.stderr)
        sys.exit(1)

    trial = study.ask() # study の内部状態が変更される
    params = []

    for i, (min_val, max_val) in enumerate(bounds):
        value = trial.suggest_float(f"param_{i}", min_val, max_val) # param_0, param_1 ...
        params.append(value)

    # study.ask() の後に、更新された study を保存する
    with open(STUDY_FILE, 'wb') as f:
        pickle.dump(study, f)

    # その後に trial を保存する
    with open(LAST_TRIAL_FILE, 'wb') as f:
        pickle.dump(trial, f)

    print(",".join(map(str, params)))

elif num_actual_args == 1: # 評価モード
    study = load_or_create_study() # 提案モードで保存された study をロードする想定

    if not os.path.exists(LAST_TRIAL_FILE):
        print(f"Error: {LAST_TRIAL_FILE} not found. Cannot report result.", file=sys.stderr)
        sys.exit(1)

    try:
        result = float(args[1])
    except ValueError:
        print(f"Error: Invalid result value '{args[1]}'. Must be a float.", file=sys.stderr)
        sys.exit(1)

    with open(LAST_TRIAL_FILE, 'rb') as f:
        trial = pickle.load(f)

    try:
        study.tell(trial, result) # ここで study は trial を知っているはず
    except KeyError as e:
        print(f"Error during study.tell (KeyError): {e}", file=sys.stderr)
        print(f"Failed to find trial with ID {trial.number if trial else 'unknown'} in the study.", file=sys.stderr)
        # デバッグ情報: study に含まれるトライアルの数やIDも出力すると役立つ
        print(f"Current study has {len(study.trials)} trials.", file=sys.stderr)
        # for t in study.trials:
        # print(f"  Trial ID: {t.number}, State: {t.state}", file=sys.stderr)
        sys.exit(1)
    except Exception as e:
        print(f"Error during study.tell (Other Exception): {e}", file=sys.stderr)
        sys.exit(1)

    # study.tell() の後に、更新された study を保存
    with open(STUDY_FILE, 'wb') as f:
        pickle.dump(study, f)

    print(f"{trial.number +1 }回目の学習を行いました.") # C#側へのフィードバック

else: # 不正な引数
    print("Error: Invalid number of arguments or argument format.", file=sys.stderr)
    print("Usage:", file=sys.stderr)
    print("  For suggesting parameters: python Bayes.py <min1> <max1> [<min2> <max2> ...]", file=sys.stderr)
    print("  For reporting result: python Bayes.py <result_value>", file=sys.stderr)
    sys.exit(1)
