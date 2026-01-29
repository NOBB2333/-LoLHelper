<script setup lang="ts">
import { computed } from 'vue'
import { config } from '@/config'
import type { SummonerInfo, GameInfo } from '@/types'

const props = defineProps<{
  player: SummonerInfo
  color: 'blue' | 'red'
}>()

// 工具函数
const getProfileIconUrl = (iconId: number) => {
  return `${config.assets.profileIconBase}/${iconId}.jpg`
}

const getChampionIconUrl = (championId: number) => {
  if (!championId) return ''
  return `${config.assets.championIconBase}/${championId}.png`
}

const getRankColor = (tier: string): string => {
  return config.rankColors[tier] || '#666'
}

const getRankName = (tier: string): string => {
  return config.tierTranslations[tier] || tier
}

const calculateKda = (kda: [number, number, number]): string => {
  const [k, d, a] = kda
  if (d === 0) return 'Perfect'
  return ((k + a) / d).toFixed(2)
}

const getKdaColor = (kda: [number, number, number]): string => {
  const [k, d, a] = kda
  const ratio = d === 0 ? 10 : (k + a) / d
  if (ratio >= 5) return '#f0a000'
  if (ratio >= 4) return '#0093ff'
  if (ratio >= 3) return '#00a350'
  return 'var(--text-secondary)'
}

// 获取开黑组颜色
const premadeColor = computed(() => {
  if (props.player.premadeGroup !== undefined && props.player.premadeGroup > 0) {
    const colorIndex = (props.player.premadeGroup - 1) % config.premadeColors.length
    return config.premadeColors[colorIndex]
  }
  return null
})

// 开黑组标签
const premadeLabel = computed(() => {
  if (props.player.premadeGroup !== undefined && props.player.premadeGroup > 0) {
    return `队${props.player.premadeGroup}`
  }
  return null
})
</script>

<template>
  <div 
    class="player-card" 
    :class="[color, { 'has-premade': premadeColor }]"
    :style="premadeColor ? ({ '--premade-color': premadeColor } as any) : undefined"
  >
    <!-- 开黑标识 - 左上角 -->
    <div v-if="premadeLabel" class="premade-badge" :style="{ backgroundColor: premadeColor ?? undefined }">
      {{ premadeLabel }}
    </div>

    <!-- 顶部：玩家基本信息 -->
    <div class="player-header">
      <!-- 头像 -->
      <div class="avatar-wrapper">
        <img 
          :src="getProfileIconUrl(player.iconId)" 
          :alt="player.name"
          class="avatar"
          @error="(e: Event) => (e.target as HTMLImageElement).src = `${config.assets.profileIconBase}/1.jpg`"
        />
        <img 
          v-if="player.championId"
          :src="getChampionIconUrl(player.championId)" 
          class="current-champion"
          @error="(e: Event) => (e.target as HTMLImageElement).style.display = 'none'"
        />
      </div>

      <!-- 中间：名字和双段位 -->
      <div class="player-info">
        <!-- 第一行：名字 -->
        <div class="name-row">
          <span class="name" :title="player.name">{{ player.name }}</span>
          <span class="tag" v-if="player.tagLine">#{{ player.tagLine }}</span>
        </div>
        
        <!-- 第二行：两个段位 -->
        <div class="ranks-row">
          <!-- 单双排 -->
          <div class="rank-item" title="单双排位">
            <span class="rank-type">单</span>
            <span class="rank-value" :style="{ color: getRankColor(player.rankInfo.solo.tier) }">
              {{ getRankName(player.rankInfo.solo.tier) }} 
              <span v-if="player.rankInfo.solo.division">{{ player.rankInfo.solo.division }}</span>
              <span v-else-if="player.rankInfo.solo.tier !== 'Unranked'" class="rank-lp">{{ player.rankInfo.solo.lp }}点</span>
            </span>
          </div>
          <!-- 灵活排 -->
          <div class="rank-item" title="灵活排位">
            <span class="rank-type">灵</span>
            <span class="rank-value" :style="{ color: getRankColor(player.rankInfo.flex.tier) }">
              {{ getRankName(player.rankInfo.flex.tier) }} 
              <span v-if="player.rankInfo.flex.division">{{ player.rankInfo.flex.division }}</span>
              <span v-else-if="player.rankInfo.flex.tier !== 'Unranked'" class="rank-lp">{{ player.rankInfo.flex.lp }}点</span>
            </span>
          </div>
        </div>
      </div>

      <!-- 右侧：数据整合区域 (完全垂直堆叠) -->
      <div class="right-stats">
        <!-- KDA -->
        <div class="stat-row-stack">
          <span class="val" :style="{ color: getKdaColor(player.kda) }">{{ calculateKda(player.kda) }}</span>
          <span class="lbl">KDA</span>
        </div>
        <!-- 胜率 -->
        <div class="stat-row-stack">
          <span class="val" :class="{ high: player.winRate >= 55, low: player.winRate < 45 }">{{ player.winRate.toFixed(0) }}%</span>
          <span class="lbl">胜率</span>
        </div>

        <!-- 10场战绩 (圆角矩形, 5x2) -->
        <div class="quick-results">
          <div 
            v-for="(game, idx) in player.recentGames.slice(0, 10)" 
            :key="idx"
            class="result-rect"
            :class="{ win: game.win && !game.remake, lose: !game.win && !game.remake, remake: game.remake }"
            :title="game.remake ? '重开' : (game.win ? '胜利' : '失败')"
          />
        </div>
      </div>
    </div>

    <!-- 详细历史战绩（可滚动） -->
    <div class="games-list">
      <div 
        v-for="(game, idx) in player.recentGames.slice(0, 20)" 
        :key="idx"
        class="game-row"
        :class="{ win: game.win && !game.remake, lose: !game.win && !game.remake, remake: game.remake }"
      >
        <!-- 英雄图标 -->
        <img 
          :src="getChampionIconUrl(game.championId)" 
          class="game-champion"
          @error="(e: Event) => (e.target as HTMLImageElement).style.opacity = '0.3'"
        />
        
        <!-- 天赋图标 -->
        <div class="runes">
          <div class="rune primary"></div>
          <div class="rune secondary"></div>
        </div>

        <!-- 比赛类型和时间（两行布局） -->
        <div class="game-info">
          <span class="game-type">{{ game.gameType || '排位赛' }}</span>
          <span class="game-time">{{ game.gameTime || '刚刚' }}</span>
        </div>

        <!-- KDA -->
        <div class="game-kda">
          <span class="kills">{{ game.kills }}</span>
          <span class="slash">/</span>
          <span class="deaths">{{ game.deaths }}</span>
          <span class="slash">/</span>
          <span class="assists">{{ game.assists }}</span>
        </div>

        <!-- 结果标签 -->
        <div class="game-result">
          {{ game.remake ? '重' : (game.win ? '胜' : '败') }}
        </div>
      </div>
    </div>
  </div>
</template>

<style scoped>
.player-card {
  background: var(--bg-secondary);
  border-radius: 8px;
  overflow: hidden;
  border: 1px solid var(--border-color);
  display: flex;
  flex-direction: column;
  position: relative;
}

.player-card.blue {
  border-top: 3px solid var(--accent-blue);
}

.player-card.red {
  border-top: 3px solid var(--accent-red);
}

/* 开黑标识 - 边框高亮 */
.player-card.has-premade {
  border: 2px solid var(--premade-color);
  box-shadow: 0 0 12px -2px var(--premade-color);
  z-index: 1;
}

/* 头部带一点颜色 */
.player-card.has-premade .player-header {
  background: linear-gradient(to right, rgba(0,0,0,0.1), transparent);
}

/* 开黑徽章 - 绝对定位左上角 */
.premade-badge {
  position: absolute;
  top: 0;
  left: 0;
  padding: 1px 6px;
  border-bottom-right-radius: 6px;
  font-size: 0.65rem;
  font-weight: 800;
  color: #fff;
  z-index: 10;
  box-shadow: 1px 1px 2px rgba(0,0,0,0.3);
  letter-spacing: 0.5px;
  line-height: 1.2;
}

/* 头部 */
.player-header {
  display: flex;
  align-items: center;
  padding: 8px 10px;
  gap: 12px;
  background: var(--bg-card);
  border-bottom: 1px solid var(--border-color);
  flex-shrink: 0;
  position: relative;
  height: 60px;
}

.avatar-wrapper {
  position: relative;
  flex-shrink: 0;
}

.avatar {
  width: 40px;
  height: 40px;
  border-radius: 50%;
  border: 2px solid var(--border-color);
  object-fit: cover;
}

.current-champion {
  position: absolute;
  bottom: -3px;
  right: -3px;
  width: 18px;
  height: 18px;
  border-radius: 4px;
  border: 1px solid var(--bg-primary);
  object-fit: cover;
}

/* 中间信息列 */
.player-info {
  flex: 1;
  min-width: 0;
  display: flex;
  flex-direction: column;
  justify-content: center;
  gap: 3px;
}

.name-row {
  display: flex;
  align-items: baseline;
  gap: 4px;
  width: 100%;
}

.name {
  font-size: 0.85rem;
  font-weight: 700;
  color: var(--text-primary);
  white-space: nowrap;
  overflow: hidden;
  text-overflow: ellipsis;
}

.tag {
  font-size: 0.7rem;
  color: var(--text-muted);
}

/* 双段位行 */
.ranks-row {
  display: flex;
  gap: 10px;
  font-size: 0.65rem;
  white-space: nowrap;
}

.rank-item {
  display: flex;
  align-items: center;
  gap: 3px;
}

.rank-type {
  color: var(--text-muted);
  background: rgba(255,255,255,0.05);
  padding: 0 3px;
  border-radius: 2px;
  font-size: 0.55rem;
}

.rank-value {
  font-weight: 600;
}

/* 右侧数据整合区 - 垂直堆叠 */
.right-stats {
  display: flex;
  flex-direction: column;
  align-items: flex-end; /* 右对齐 */
  justify-content: center;
  gap: 3px; /* 紧凑间距 */
  flex-shrink: 0;
}

/* 数值行 (KDA/胜率) */
.stat-row-stack {
  display: flex;
  align-items: baseline;
  gap: 3px;
  line-height: 1.1;
  height: 13px; /* 固定高度 */
}

.stat-row-stack .val {
  font-size: 0.8rem;
  font-weight: 700;
}

.stat-row-stack .val.high { color: var(--accent-green); }
.stat-row-stack .val.low { color: var(--accent-red); }

.stat-row-stack .lbl {
  font-size: 0.55rem;
  color: var(--text-muted);
  text-transform: uppercase;
  margin-left: 1px;
}

/* 10场战绩 - 圆角正方形 - 5x2 */
.quick-results {
  display: grid;
  grid-template-columns: repeat(5, 1fr);
  gap: 2px;
  width: 48px;
  margin-top: 2px;
}

.result-rect {
  width: 8px; /* 矩形宽度 */
  height: 8px; /* 矩形高度 */
  border-radius: 2px; /* 圆角 */
    background: var(--border-color); /* 默认颜色，便于看到元素存在 */
}

.result-rect.win { background: #22c55e !important; }
.result-rect.lose { background: #ef4444 !important; }
.result-rect.remake { background: #666 !important; }

/* 历史战绩列表（可滚动） */
.games-list {
  flex: 1;
  overflow-y: auto;
  min-height: 0;
  max-height: 380px; 
}

.game-row {
  display: flex;
  align-items: center;
  padding: 4px 8px; /* 稍微减小高度 */
  gap: 8px;
  border-bottom: 1px solid rgba(255,255,255,0.02);
  transition: background 0.15s;
  height: 34px;
}

.game-row:last-child {
  border-bottom: none;
}

.game-row:hover {
  background: rgba(255,255,255,0.04);
}

.game-row.win {
  border-left: 3px solid var(--accent-green);
  background: rgba(34, 197, 94, 0.04);
}

.game-row.lose {
  border-left: 3px solid var(--accent-red);
  background: rgba(239, 68, 68, 0.04);
}

.game-row.remake {
  border-left: 3px solid var(--text-muted);
  background: rgba(100,100,100,0.04);
}

.game-champion {
  width: 26px; /* 稍微缩小 */
  height: 26px;
  border-radius: 4px;
  object-fit: cover;
  border: 1px solid var(--border-color);
  flex-shrink: 0;
}

.runes {
  display: flex;
  flex-direction: column;
  gap: 2px;
  flex-shrink: 0;
}

.rune {
  width: 12px;
  height: 12px;
  border-radius: 50%;
  background: var(--border-color);
}

.rune.primary {
  background: linear-gradient(135deg, #c89b3c, #785a28);
}

.rune.secondary {
  background: linear-gradient(135deg, #5383e8, #3a5ba0);
  width: 10px;
  height: 10px;
}

/* 比赛类型和时间（两行布局） */
.game-info {
  display: flex;
  flex-direction: column;
  min-width: 60px;
  flex: 1;
  justify-content: center;
}

.game-type {
  font-size: 0.7rem;
  color: var(--text-primary);
  font-weight: 500;
  white-space: nowrap;
  overflow: hidden;
  text-overflow: ellipsis;
  line-height: 1.2;
}

.game-time {
  font-size: 0.6rem;
  color: var(--text-muted);
  line-height: 1.2;
}

.game-kda {
  display: flex;
  align-items: center;
  gap: 2px;
  font-size: 0.75rem;
  min-width: 55px;
  flex-shrink: 0;
}

.kills { color: var(--text-primary); font-weight: 600; }
.deaths { color: var(--accent-red); font-weight: 600; }
.assists { color: var(--text-secondary); }
.slash { color: var(--text-muted); font-size: 0.65rem; }

.game-result {
  font-size: 0.65rem;
  font-weight: 600; /* 更醒目 */
  padding: 1px 4px;
  border-radius: 3px;
  flex-shrink: 0;
  min-width: 20px;
  text-align: center;
}

.game-row.win .game-result {
  color: var(--accent-green);
  background: rgba(34, 197, 94, 0.15);
}

.game-row.lose .game-result {
  color: var(--accent-red);
  background: rgba(239, 68, 68, 0.15);
}

.game-row.remake .game-result {
  color: var(--text-muted);
  background: rgba(100,100,100,0.15);
}

/* 滚动条样式 */
.games-list::-webkit-scrollbar {
  width: 4px;
}

.games-list::-webkit-scrollbar-track {
  background: transparent;
}

.games-list::-webkit-scrollbar-thumb {
  background: var(--border-color);
  border-radius: 2px;
}

.games-list::-webkit-scrollbar-thumb:hover {
  background: var(--text-muted);
}
</style>
