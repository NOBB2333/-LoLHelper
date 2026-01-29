<script setup lang="ts">
import { inject, type Ref } from 'vue'
import MatchDashboard from '@/components/MatchDashboard.vue'
import type { GameSessionInfo } from '@/types'

// 从 App.vue 注入状态（inject 返回的 Ref 在模板中会自动解包）
const isConnected = inject<Ref<boolean>>('isConnected')!
const gamePhase = inject<Ref<string>>('gamePhase')!
const gameInfo = inject<Ref<GameSessionInfo | null>>('gameInfo')!
const loading = inject<Ref<boolean>>('loading')!
const errorMessage = inject<Ref<string>>('errorMessage')!
const actions = inject<{
  connect: () => void
  refresh: () => void
  loadMock: () => void
}>('actions')!
</script>

<template>
  <div class="game-page">
    <!-- 页面标题栏 -->
    <div class="page-header">
      <div class="header-left">
        <h1>🎮 对局信息</h1>
        <span class="status-badge" :class="{ connected: isConnected }">
          {{ isConnected ? '已连接' : '未连接' }}
        </span>
        <span v-if="gamePhase !== 'None'" class="phase-badge">
          {{ gamePhase }}
        </span>
      </div>
      <div class="header-actions">
        <button class="btn icon" @click="actions.refresh" title="刷新">
          🔄
        </button>
        <button class="btn icon" @click="actions.loadMock" title="测试数据">
          🧪
        </button>
        <button 
          v-if="!isConnected" 
          class="btn primary small" 
          @click="actions.connect"
        >
          连接客户端
        </button>
      </div>
    </div>

    <!-- 主内容 -->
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
          <button class="btn primary" @click="actions.connect" v-if="!isConnected">
            连接客户端
          </button>
          <button class="btn secondary" @click="actions.loadMock">
            加载测试数据
          </button>
        </div>
      </div>
    </main>
  </div>
</template>

<style scoped>
.game-page {
  height: 100%;
  display: flex;
  flex-direction: column;
  padding: 16px;
  gap: 12px;
  overflow: hidden;
}

.page-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  flex-shrink: 0;
}

.header-left {
  display: flex;
  align-items: center;
  gap: 12px;
}

.header-left h1 {
  font-size: 1.25rem;
  font-weight: 600;
}

.status-badge {
  font-size: 0.75rem;
  padding: 4px 10px;
  border-radius: 12px;
  background: var(--bg-card);
  color: var(--text-muted);
}

.status-badge.connected {
  background: rgba(16, 185, 129, 0.15);
  color: var(--accent-green);
}

.phase-badge {
  font-size: 0.75rem;
  padding: 4px 10px;
  border-radius: 12px;
  background: rgba(59, 130, 246, 0.15);
  color: var(--accent-blue);
}

.header-actions {
  display: flex;
  gap: 8px;
  align-items: center;
}

.btn.icon {
  width: 32px;
  height: 32px;
  padding: 0;
  border-radius: 6px;
  background: var(--bg-card);
  border: 1px solid var(--border-color);
  cursor: pointer;
  font-size: 1rem;
  display: flex;
  align-items: center;
  justify-content: center;
  transition: all 0.2s;
}

.btn.icon:hover {
  background: var(--bg-secondary);
  border-color: var(--accent-blue);
}

.btn.small {
  padding: 6px 12px;
  font-size: 0.8rem;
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
