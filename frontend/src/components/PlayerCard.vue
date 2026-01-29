<script setup lang="ts">
import { computed } from 'vue'
import { config } from '@/config'
import type { SummonerInfo } from '@/types'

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

const getKdaColorClass = (kda: [number, number, number]): string => {
  const [k, d, a] = kda
  const ratio = d === 0 ? 10 : (k + a) / d
  if (ratio >= 5) return 'text-warning'
  if (ratio >= 4) return 'text-info'
  if (ratio >= 3) return 'text-success'
  return 'text-base-content/70'
}

// 开黑组
const premadeColor = computed(() => {
  if (props.player.premadeGroup !== undefined && props.player.premadeGroup > 0) {
    const colorIndex = (props.player.premadeGroup - 1) % config.premadeColors.length
    return config.premadeColors[colorIndex]
  }
  return null
})

const premadeLabel = computed(() => {
  if (props.player.premadeGroup !== undefined && props.player.premadeGroup > 0) {
    return `队${props.player.premadeGroup}`
  }
  return null
})
</script>

<template>
  <div 
    class="card bg-base-200 border overflow-hidden flex flex-col contain-content"
    :class="[
      color === 'blue' ? 'border-t-info border-t-2' : 'border-t-error border-t-2',
      premadeColor ? 'ring-2' : ''
    ]"
    :style="premadeColor ? { '--tw-ring-color': premadeColor } : undefined"
  >
    <!-- 开黑标识 -->
    <div 
      v-if="premadeLabel" 
      class="absolute top-0 left-0 text-xs font-bold text-white px-2 py-0.5 rounded-br-lg z-10"
      :style="{ backgroundColor: premadeColor ?? undefined }"
    >
      {{ premadeLabel }}
    </div>

    <!-- 头部：玩家信息 -->
    <div class="flex items-center gap-3 p-3 bg-base-100 border-b border-base-300 relative">
      <!-- 头像 -->
      <div class="relative flex-shrink-0">
        <img 
          :src="getProfileIconUrl(player.iconId)" 
          :alt="player.name"
          class="w-10 h-10 rounded-full border-2 border-base-300 object-cover"
          @error="(e: Event) => (e.target as HTMLImageElement).src = `${config.assets.profileIconBase}/1.jpg`"
        />
        <img 
          v-if="player.championId"
          :src="getChampionIconUrl(player.championId)" 
          class="absolute -bottom-1 -right-1 w-5 h-5 rounded border border-base-100 object-cover"
          @error="(e: Event) => (e.target as HTMLImageElement).style.display = 'none'"
        />
      </div>

      <!-- 名字和段位 -->
      <div class="flex-1 min-w-0">
        <div class="flex items-baseline gap-1">
          <span class="font-bold text-sm truncate">{{ player.name }}</span>
          <span v-if="player.tagLine" class="text-xs text-base-content/50">#{{ player.tagLine }}</span>
        </div>
        <div class="flex gap-3 text-xs mt-0.5">
          <span>
            单 <span :style="{ color: getRankColor(player.rankInfo.solo.tier) }" class="font-semibold">
              {{ getRankName(player.rankInfo.solo.tier) }}
              <template v-if="player.rankInfo.solo.division">{{ player.rankInfo.solo.division }}</template>
              <template v-else-if="player.rankInfo.solo.tier !== 'Unranked'">{{ player.rankInfo.solo.lp }}点</template>
            </span>
          </span>
          <span>
            灵 <span :style="{ color: getRankColor(player.rankInfo.flex.tier) }" class="font-semibold">
              {{ getRankName(player.rankInfo.flex.tier) }}
              <template v-if="player.rankInfo.flex.division">{{ player.rankInfo.flex.division }}</template>
              <template v-else-if="player.rankInfo.flex.tier !== 'Unranked'">{{ player.rankInfo.flex.lp }}点</template>
            </span>
          </span>
        </div>
      </div>

      <!-- 右侧数据 -->
      <div class="flex flex-col items-end gap-0.5 flex-shrink-0">
        <div class="flex items-baseline gap-1">
          <span :class="getKdaColorClass(player.kda)" class="font-bold text-sm">{{ calculateKda(player.kda) }}</span>
          <span class="text-xs text-base-content/50">KDA</span>
        </div>
        <div class="flex items-baseline gap-1">
          <span 
            class="font-bold text-sm"
            :class="player.winRate >= 55 ? 'text-success' : player.winRate < 45 ? 'text-error' : ''"
          >
            {{ player.winRate.toFixed(0) }}%
          </span>
          <span class="text-xs text-base-content/50">胜率</span>
        </div>
        <!-- 10场胜负 -->
        <div class="grid grid-cols-5 gap-0.5 mt-1">
          <div 
            v-for="(game, idx) in player.recentGames.slice(0, 10)" 
            :key="idx"
            class="w-2 h-2 rounded-sm"
            :class="[
              game.remake ? 'bg-base-content/30' : game.win ? 'bg-success' : 'bg-error'
            ]"
            :title="game.remake ? '重开' : (game.win ? '胜利' : '失败')"
          />
        </div>
      </div>
    </div>

    <!-- 历史战绩列表 -->
    <div class="flex-1 overflow-y-auto scrollbar-thin max-h-80">
      <div 
        v-for="(game, idx) in player.recentGames.slice(0, 20)" 
        :key="idx"
        class="flex items-center gap-2 px-2 py-1.5 border-b border-base-300/50 hover:bg-base-300/30 transition-colors"
        :class="[
          game.remake ? 'border-l-2 border-l-base-content/30 bg-base-content/5' : 
          game.win ? 'border-l-2 border-l-success bg-success/5' : 'border-l-2 border-l-error bg-error/5'
        ]"
      >
        <!-- 英雄图标 -->
        <img 
          :src="getChampionIconUrl(game.championId)" 
          class="w-7 h-7 rounded object-cover border border-base-300 flex-shrink-0"
          @error="(e: Event) => (e.target as HTMLImageElement).style.opacity = '0.3'"
        />
        
        <!-- 天赋占位 -->
        <div class="flex flex-col gap-0.5 flex-shrink-0">
          <div class="w-3 h-3 rounded-full bg-gradient-to-br from-amber-500 to-amber-700"></div>
          <div class="w-2.5 h-2.5 rounded-full bg-gradient-to-br from-blue-400 to-blue-600"></div>
        </div>

        <!-- 比赛信息 -->
        <div class="flex flex-col flex-1 min-w-0">
          <span class="text-xs font-medium truncate">{{ game.gameType || '排位赛' }}</span>
          <span class="text-xs text-base-content/50">{{ game.gameTime || '刚刚' }}</span>
        </div>

        <!-- KDA -->
        <div class="flex items-center gap-0.5 text-xs flex-shrink-0 min-w-14">
          <span class="font-semibold">{{ game.kills }}</span>
          <span class="text-base-content/50">/</span>
          <span class="font-semibold text-error">{{ game.deaths }}</span>
          <span class="text-base-content/50">/</span>
          <span class="text-base-content/70">{{ game.assists }}</span>
        </div>

        <!-- 结果 -->
        <div 
          class="text-xs font-bold px-1.5 py-0.5 rounded flex-shrink-0"
          :class="[
            game.remake ? 'bg-base-content/10 text-base-content/50' : 
            game.win ? 'bg-success/20 text-success' : 'bg-error/20 text-error'
          ]"
        >
          {{ game.remake ? '重' : (game.win ? '胜' : '败') }}
        </div>
      </div>
    </div>
  </div>
</template>
