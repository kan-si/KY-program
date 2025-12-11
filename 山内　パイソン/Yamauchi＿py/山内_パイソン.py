import matplotlib.pyplot as plt
from matplotlib import rcParams
from mpl_toolkits.mplot3d import Axes3D
import pandas as pd
from collections import Counter

# 日本語フォントを設定（Windows用: メイリオ / Mac用: ヒラギノ角ゴ / Linux用: Takaoなど）
rcParams['font.family'] = 'Meiryo'  # Windows
# rcParams['font.family'] = 'Hiragino Sans'  # Macの場合
# rcParams['font.family'] = 'TakaoGothic'  # Linuxの場合

# TSVファイルからデータを読み込む
tsv_file = 'data.tsv'  # TSVファイルのパスを指定
data = pd.read_csv(tsv_file, sep='\t', header=None, names=['x', 'y', 'z'])

# 各列を変数に割り当て
x = data['x']
y = data['y']
z = data['z']

# 重複データのカウント
coordinates = list(zip(x, y, z))  # (x, y, z) のリストを作成
counts = Counter(coordinates)  # 各座標の出現回数をカウント

# 各点のサイズを設定（一定サイズ）
sizes = [10 for _ in coordinates]

# 3Dプロットのセットアップ
fig = plt.figure(figsize=(12, 8))
ax = fig.add_subplot(111, projection='3d')

# 散布図を描画（zの値で色を変える）
scatter = ax.scatter(x, y, z, s=sizes, c=z, cmap='gray', alpha=0.8)

# カラーバーを追加
cbar = plt.colorbar(scatter, ax=ax, shrink=0.5, aspect=10)
cbar.set_label('Z 値')

# 軸ラベルを日本語で設定
ax.set_xlabel('稼働率')
ax.set_ylabel('ΔT以降の納期余裕時間')
ax.set_zlabel('平均納期遅れ時間')

# X軸を反転
ax.invert_xaxis()

# グラフを表示
plt.show()












