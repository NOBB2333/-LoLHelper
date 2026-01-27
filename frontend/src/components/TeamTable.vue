<script setup lang="ts">
import { computed } from 'vue'
import { config } from '@/config'
import type { SummonerInfo } from '@/types'

const props = defineProps<{
  players: SummonerInfo[]
  teamName: string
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
</script>

<template>
  <div class="team-table" :class="color">
    <div class="team-header">{{ teamName }}</div>
    <div class="players-list">
      <div v-for="player in players" :key="player.puuid" class="player-row">
        <!-- 头像 & 英雄 -->
        <div class="avatar-section">
          <div class="avatar-wrapper">
            <img 
              :src="getProfileIconUrl(player.iconId)" 
              :alt="player.name"
              class="avatar"
              @error="(e: Event) => (e.target as HTMLImageElement).src = `${config.assets.profileIconBase}/1.jpg`"
            />
            <span class="level">{{ player.level }}</span>
            <img 
              v-if="player.championId"
              :src="getChampionIconUrl(player.championId)" 
              class="champion-icon"
              @error="(e: Event) => (e.target as HTMLImageElement).style.display = 'none'"
            />
          </div>
        </div>

        <!-- 召唤师信息 -->
        <div class="summoner-info">
          <div class="name-row">
            <span class="name">{{ player.name }}</span>
            <span class="tag" v-if="player.tagLine">#{{ player.tagLine }}</span>
          </div>
          <div class="rank" :style="{ color: getRankColor(player.rankInfo.solo.tier) }">
            {{ player.rankInfo.solo.tier }} {{ player.rankInfo.solo.division }}
            <span class="lp" v-if="player.rankInfo.solo.tier !== 'Unranked'">
              {{ player.rankInfo.solo.lp }}LP
            </span>
          </div>
        </div>

        <!-- 数据统计 -->
        <div class="stats">
          <div class="stat-item">
            <span class="label">KDA</span>
            <span class="value" :style="{ color: getKdaColor(player.kda) }">
              {{ calculateKda(player.kda) }}
            </span>
          </div>
          <div class="stat-item">
            <span class="label">胜率</span>
            <span class="value" :class="{ high: player.winRate >= 55, low: player.winRate < 45 }">
              {{ player.winRate.toFixed(0) }}%
            </span>
          </div>
        </div>

        <!-- 近期战绩 -->
        <div class="recent-games">
          <div 
            v-for="(game, idx) in player.recentGames.slice(0, 10)" 
            :key="idx"
            class="game-dot"
            :class="{ win: game.win && !game.remake, lose: !game.win && !game.remake, remake: game.remake }"
            :title="`${game.kills}/${game.deaths}/${game.assists}`"
          >
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<style scoped>
.team-table {
  background: var(--bg-primary);
  border-radius: 10px;
  flex: 1;
  display: flex;
  flex-direction: column;
  border: 1px solid var(--border-color);
  overflow: hidden;
}

.team-table.blue { border-top: 4px solid var(--accent-blue); }
.team-table.red { border-top: 4px solid var(--accent-red); }

.team-header {
  padding: 10px 16px;
  font-weight: bold;
  font-size: 14px;
  background: var(--bg-secondary);
  color: var(--text-secondary);
  border-bottom: 1px solid var(--border-color);
}

.players-list {
  display: flex;
  flex-direction: column;
}

.player-row {
  display: flex;
  align-items: center;
  padding: 10px 16px;
  background: var(--bg-secondary);
  border-bottom: 1px solid var(--border-color);
  transition: background 0.2s;
  gap: 16px;
}

.player-row:last-child {
  border-bottom: none;
}

.player-row:hover {
  background: var(--bg-card);
}

/* 头像 */
.avatar-section {
  flex-shrink: 0;
}

.avatar-wrapper {
  position: relative;
  width: 50px;
  height: 50px;
}

.avatar {
  width: 50px;
  height: 50px;
  border-radius: 50%;
  border: 2px solid var(--border-color);
  object-fit: cover;
}

.level {
  position: absolute;
  bottom: -4px;
  right: -4px;
  background: var(--bg-primary);
  color: var(--text-secondary);
  font-size: 0.65rem;
  font-weight: 700;
  padding: 2px 6px;
  border-radius: 8px;
  border: 1px solid var(--border-color);
}

.champion-icon {
  position: absolute;
  top: -6px;
  right: -6px;
  width: 24px;
  height: 24px;
  border-radius: 50%;
  border: 2px solid var(--bg-primary);
  object-fit: cover;
}

/* 召唤师信息 */
.summoner-info {
  flex: 1;
  min-width: 0;
}

.name-row {
  display: flex;
  align-items: baseline;
  gap: 4px;
  margin-bottom: 2px;
}

.name {
  font-size: 0.95rem;
  font-weight: 600;
  color: var(--text-primary);
  white-space: nowrap;
  overflow: hidden;
  text-overflow: ellipsis;
}

.tag {
  font-size: 0.75rem;
  color: var(--text-muted);
}

.rank {
  font-size: 0.8rem;
  font-weight: 500;
}

.lp {
  font-size: 0.7rem;
  opacity: 0.8;
  margin-left: 4px;
}

/* 统计 */
.stats {
  display: flex;
  gap: 16px;
}

.stat-item {
  display: flex;
  flex-direction: column;
  align-items: center;
  min-width: 45px;
}

.label {
  font-size: 0.65rem;
  color: var(--text-muted);
  text-transform: uppercase;
}

.value {
  font-size: 0.9rem;
  font-weight: 700;
}

.value.high { color: var(--accent-green); }
.value.low { color: var(--accent-red); }

/* 近期战绩 */
.recent-games {
  display: grid;
  grid-template-columns: repeat(5, 1fr);
  gap: 3px;
  width: 55px;
}

.game-dot {
  width: 9px;
  height: 9px;
  border-radius: 2px;
  transition: transform 0.15s;
}

.game-dot:hover {
  transform: scale(1.3);
}

.game-dot.win { background: var(--accent-green); }
.game-dot.lose { background: var(--accent-red); }
.game-dot.remake { background: var(--text-muted); }
</style>
