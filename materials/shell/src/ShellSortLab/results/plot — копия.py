import pandas as pd
import matplotlib.pyplot as plt
import glob
import os

# --- УМНЫЙ ПОИСК ПАПКИ ---
# Эта строка находит папку, в которой физически лежит сам файл plot.py
SCRIPT_DIR = os.path.dirname(os.path.abspath(__file__))
os.chdir(SCRIPT_DIR) # Переходим в эту папку

# --- 1. Настройка стилей графиков ---
plt.rcParams['figure.figsize'] = (18, 5)
plt.rcParams['axes.grid'] = True
plt.rcParams['grid.alpha'] = 0.3
plt.rcParams['grid.linestyle'] = '--'

STYLES = {
    'div2': {'color': '#1f77b4', 'marker': 'o', 'label': 'Div2 (n/2)'},
    'div3': {'color': '#ff7f0e', 'marker': 's', 'label': 'Div3 (n/3)'},
    'fibprod': {'color': '#2ca02c', 'marker': '^', 'label': 'FibProd'}
}

def load_data():
    print(f"Ищем файлы в папке: {SCRIPT_DIR}")
    
    # Ищем файлы
    counts_files = glob.glob("*counts*.csv")
    times_files = glob.glob("*times*.csv")
    
    if not counts_files or not times_files:
        print("Файлы в папке:", os.listdir('.'))
        raise FileNotFoundError("CSV файлы не найдены! Убедитесь, что они лежат в одной папке с plot.py")
        
    counts_file = max(counts_files, key=os.path.getctime)
    times_file = max(times_files, key=os.path.getctime)
    
    print(f"Найден файл сравнений: {counts_file}")
    print(f"Найден файл времени: {times_file}")
    
    df_counts = pd.read_csv(counts_file)
    df_times = pd.read_csv(times_file)
    return df_counts, df_times

def process_counts(df):
    df_median = df.groupby(['sequence', 'n'])[['comparisons', 'writes']].median().reset_index()
    return df_median

def process_times(df):
    df_clean = df[df['is_warmup'] == False].copy()
    median_per_seed = df_clean.groupby(['sequence', 'n', 'seed'])['ms'].median().reset_index()
    df_median = median_per_seed.groupby(['sequence', 'n'])['ms'].median().reset_index()
    return df_median

def plot_graphs(df_counts, df_times):
    fig, axes = plt.subplots(1, 3, figsize=(18, 5))
    
    # --- График 1: Сравнения ---
    ax = axes[0]
    for seq in df_counts['sequence'].unique():
        subset = df_counts[df_counts['sequence'] == seq]
        style = STYLES.get(seq, {'color': 'gray', 'marker': 'x', 'label': seq})
        ax.plot(subset['n'], subset['comparisons'], marker=style['marker'], 
                color=style['color'], label=style['label'], linewidth=2)
    ax.set_xscale('log')
    ax.set_yscale('log')
    ax.set_xlabel('Размер массива (n)')
    ax.set_ylabel('Количество сравнений')
    ax.set_title('Сравнения от размера массива')
    ax.legend()

    # --- График 2: Записи ---
    ax = axes[1]
    for seq in df_counts['sequence'].unique():
        subset = df_counts[df_counts['sequence'] == seq]
        style = STYLES.get(seq, {'color': 'gray', 'marker': 'x', 'label': seq})
        ax.plot(subset['n'], subset['writes'], marker=style['marker'], 
                color=style['color'], label=style['label'], linewidth=2)
    ax.set_xscale('log')
    ax.set_yscale('log')
    ax.set_xlabel('Размер массива (n)')
    ax.set_ylabel('Количество записей')
    ax.set_title('Записи от размера массива')
    ax.legend()

    # --- График 3: Время ---
    ax = axes[2]
    for seq in df_times['sequence'].unique():
        subset = df_times[df_times['sequence'] == seq]
        style = STYLES.get(seq, {'color': 'gray', 'marker': 'x', 'label': seq})
        ax.plot(subset['n'], subset['ms'], marker=style['marker'], 
                color=style['color'], label=style['label'], linewidth=2)
    ax.set_xscale('log')
    ax.set_yscale('log')
    ax.set_xlabel('Размер массива (n)')
    ax.set_ylabel('Время (мс)')
    ax.set_title('Время сортировки от размера массива')
    ax.legend()

    plt.tight_layout()
    plt.savefig('graphs_reversed.png', dpi=300)
    print("Успех! Графики сохранены в файл 'graphs_reversed.png'")
    plt.show()

if __name__ == "__main__":
    try:
        df_counts_raw, df_times_raw = load_data()
        df_counts_median = process_counts(df_counts_raw)
        df_times_median = process_times(df_times_raw)
        plot_graphs(df_counts_median, df_times_median)
    except Exception as e:
        print(f"Ошибка: {e}")