<script setup lang="ts">
import PlayerCard from '@/components/PlayerCard.vue'
import type { GameSessionInfo } from '@/types'
import { Shield, Swords, Gamepad2, Keyboard } from 'lucide-vue-next'

defineProps<{
  data: GameSessionInfo | null
}>()
</script>

<template>
  <div class="h-full flex flex-col">
    <div v-if="data" class="flex flex-col gap-4 p-3 h-full">
      <!-- 蓝队 -->
      <div class="flex-1 flex gap-3 min-h-0 bg-base-300/30 rounded-xl p-3 border border-info/20">
        <div class="flex flex-col items-center justify-center px-2 py-4 rounded-lg bg-info/20 text-info font-bold gap-1 min-w-8">
          <Shield class="w-5 h-5" />
          <span class="text-xs">蓝</span>
          <span class="text-xs">队</span>
        </div>
        <div class="flex-1 flex gap-3 overflow-x-auto scrollbar-thin">
          <PlayerCard 
            v-for="player in data.allySummoners" 
            :key="player.puuid"
            :player="player"
            color="blue"
            class="flex-1 min-w-56 max-w-72"
          />
        </div>
      </div>

      <!-- 红队 -->
      <div class="flex-1 flex gap-3 min-h-0 bg-base-300/30 rounded-xl p-3 border border-error/20">
        <div class="flex flex-col items-center justify-center px-2 py-4 rounded-lg bg-error/20 text-error font-bold gap-1 min-w-8">
          <Swords class="w-5 h-5" />
          <span class="text-xs">红</span>
          <span class="text-xs">队</span>
        </div>
        <div class="flex-1 flex gap-3 overflow-x-auto scrollbar-thin">
          <PlayerCard 
            v-for="player in data.enemySummoners" 
            :key="player.puuid"
            :player="player"
            color="red"
            class="flex-1 min-w-56 max-w-72"
          />
        </div>
      </div>
    </div>

    <div v-else class="flex flex-col items-center justify-center h-full text-base-content/50">
      <Gamepad2 class="w-12 h-12 opacity-30 mb-4" />
      <p>暂无对局数据</p>
      <p class="text-sm mt-2 opacity-60 flex items-center gap-2">
        按 <kbd class="kbd kbd-sm">Alt</kbd> + <kbd class="kbd kbd-sm">Space</kbd> 显示/隐藏窗口
      </p>
    </div>
  </div>
</template>
