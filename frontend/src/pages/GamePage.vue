<script setup lang="ts">
import AppHeader from '@/components/AppHeader.vue'
import MatchDashboard from '@/components/MatchDashboard.vue'
import type { GameSessionInfo } from '@/types'

defineProps<{
  isConnected: boolean
  gamePhase: string
  gameInfo: GameSessionInfo | null
  loading: boolean
  errorMessage?: string
}>()

defineEmits(['connect', 'refresh', 'mock'])
</script>

<template>
  <div class="container">
    <AppHeader 
      :is-connected="isConnected"
      :game-phase="gamePhase"
      @connect="$emit('connect')"
      @refresh="$emit('refresh')"
      @mock="$emit('mock')"
    />

    <main class="main">
      <!-- 错误提示 -->
      <div v-if="errorMessage" class="error-banner">
        {{ errorMessage }}
      </div>

      <!-- 加载状态 -->
      <div v-else-if="loading" class="loading-state">
        <div class="spinner"></div>
        <p>正在获取对局信息...</p>
      </div>

      <!-- 对局面板 -->
      <div v-else-if="gameInfo" class="dashboard-wrapper">
        <MatchDashboard :data="gameInfo" />
      </div>

      <!-- 空状态 -->
      <div v-else class="empty-state">
        <div class="empty-icon">🎮</div>
        <h2>暂无对局数据</h2>
        <p>按 <kbd>Alt</kbd> + <kbd>Space</kbd> 快速显示/隐藏</p>
        <div class="empty-actions">
          <button class="btn primary" @click="$emit('connect')" v-if="!isConnected">
            连接客户端
          </button>
          <button class="btn secondary" @click="$emit('mock')">
            加载测试数据
          </button>
        </div>
      </div>
    </main>
  </div>
</template>

<style scoped>
.container {
  height: 100vh;
  display: flex;
  flex-direction: column;
  padding: 12px;
  gap: 12px;
  overflow: hidden;
}

.main {
  flex: 1;
  display: flex;
  flex-direction: column;
  min-height: 0;
}

.dashboard-wrapper {
  flex: 1;
  background: var(--bg-secondary);
  border-radius: 10px;
  overflow: hidden;
  border: 1px solid var(--border-color);
  min-height: 0;
}

/* 加载状态 */
.loading-state {
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  flex: 1;
  gap: 16px;
  color: var(--text-secondary);
}

.spinner {
  width: 36px;
  height: 36px;
  border: 3px solid var(--border-color);
  border-top-color: var(--accent-blue);
  border-radius: 50%;
  animation: spin 1s linear infinite;
}

@keyframes spin {
  to { transform: rotate(360deg); }
}

/* 空状态 */
.empty-state {
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  flex: 1;
  text-align: center;
}

.empty-icon {
  font-size: 3rem;
  margin-bottom: 12px;
  opacity: 0.5;
}

.empty-state h2 {
  font-size: 1.2rem;
  margin-bottom: 6px;
  color: var(--text-secondary);
}

.empty-state p {
  color: var(--text-muted);
  margin-bottom: 20px;
  font-size: 0.9rem;
}

kbd {
  background: var(--bg-card);
  padding: 3px 8px;
  border-radius: 4px;
  border: 1px solid var(--border-color);
  font-family: monospace;
  font-size: 0.85rem;
}

.empty-actions {
  display: flex;
  gap: 10px;
}

.error-banner {
  background: rgba(239, 68, 68, 0.15);
  border: 1px solid var(--accent-red);
  color: var(--accent-red);
  padding: 12px;
  border-radius: 6px;
  margin-bottom: 12px;
  text-align: center;
  font-size: 0.9rem;
}
</style>
