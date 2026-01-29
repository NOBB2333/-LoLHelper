<script setup lang="ts">
import PlayerCard from '@/components/PlayerCard.vue'
import type { GameSessionInfo } from '@/types'

defineProps<{
  data: GameSessionInfo | null
}>()
</script>

<template>
  <div class="match-dashboard">
    <div v-if="data" class="teams-layout">
      <!-- 蓝队 - 第一行 -->
      <div class="team-row blue">
        <div class="team-label">
          <span class="team-icon">🛡️</span>
          <span class="team-char">蓝</span>
          <span class="team-char">队</span>
        </div>
        <div class="players-row">
          <PlayerCard 
            v-for="player in data.allySummoners" 
            :key="player.puuid"
            :player="player"
            color="blue"
          />
        </div>
      </div>

      <!-- 红队 - 第二行 -->
      <div class="team-row red">
        <div class="team-label">
          <span class="team-icon">⚔️</span>
          <span class="team-char">红</span>
          <span class="team-char">队</span>
        </div>
        <div class="players-row">
          <PlayerCard 
            v-for="player in data.enemySummoners" 
            :key="player.puuid"
            :player="player"
            color="red"
          />
        </div>
      </div>
    </div>

    <div v-else class="empty-state">
      <div class="empty-icon">🎮</div>
      <p>暂无对局数据</p>
      <p class="hint">按 Alt + Space 显示/隐藏窗口</p>
    </div>
  </div>
</template>

<style scoped>
.match-dashboard {
  height: 100%;
  display: flex;
  flex-direction: column;
}

.teams-layout {
  display: flex;
  flex-direction: column;
  gap: 12px;
  padding: 12px;
  height: 100%;
}

.team-row {
  flex: 1;
  display: flex;
  align-items: stretch;
  gap: 8px;
  min-height: 0;
}

.team-label {
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  padding: 8px 4px;
  border-radius: 6px;
  font-weight: 700;
  gap: 2px;
  min-width: 24px;
  max-width: 24px;
}

.team-row.blue .team-label {
  background: linear-gradient(180deg, rgba(59, 130, 246, 0.3), rgba(59, 130, 246, 0.1));
  color: var(--accent-blue);
  border: 1px solid rgba(59, 130, 246, 0.3);
}

.team-row.red .team-label {
  background: linear-gradient(180deg, rgba(239, 68, 68, 0.3), rgba(239, 68, 68, 0.1));
  color: var(--accent-red);
  border: 1px solid rgba(239, 68, 68, 0.3);
}

.team-icon {
  font-size: 0.9rem;
}

.team-char {
  font-size: 0.7rem;
  line-height: 1.2;
}

.players-row {
  flex: 1;
  display: flex;
  gap: 8px;
  overflow-x: auto;
}

.players-row > * {
  flex: 1;
  min-width: 220px;
  max-width: 300px;
}

.empty-state {
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  height: 100%;
  text-align: center;
  color: var(--text-muted);
}

.empty-icon {
  font-size: 3rem;
  margin-bottom: 12px;
  opacity: 0.5;
}

.hint {
  font-size: 0.8rem;
  margin-top: 8px;
  opacity: 0.6;
}
</style>
