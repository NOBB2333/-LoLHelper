<script setup lang="ts">
import { inject, onMounted, type Ref } from 'vue'
import MatchDashboard from '@/components/MatchDashboard.vue'
import type { GameSessionInfo } from '@/types'
import { Gamepad2, RefreshCw, FlaskConical, Link, AlertCircle, Loader2, Command, Keyboard } from 'lucide-vue-next'

// 从 App.vue 注入状态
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

// 页面加载时，如果没有数据就自动加载 mock
onMounted(() => {
  if (!gameInfo.value && !loading.value) {
    actions.loadMock()
  }
})
</script>

<template>
  <div class="h-full flex flex-col p-4 gap-3" data-theme="dark">
    <!-- 页面标题栏 -->
    <div class="flex justify-between items-center flex-shrink-0">
      <div class="flex items-center gap-3">
        <h1 class="text-xl font-semibold flex items-center gap-2">
          <Gamepad2 class="w-5 h-5" />
          对局信息
        </h1>
        <span 
          class="badge badge-sm"
          :class="isConnected ? 'badge-success' : 'badge-error'"
        >
          {{ isConnected ? '已连接' : '未连接' }}
        </span>
        <span v-if="gamePhase !== 'None'" class="badge badge-info badge-sm">
          {{ gamePhase }}
        </span>
      </div>
      <div class="flex gap-2 items-center">
        <button class="btn btn-sm btn-square btn-ghost" @click="actions.refresh" title="刷新">
          <RefreshCw class="w-4 h-4" />
        </button>
        <button class="btn btn-sm btn-square btn-ghost" @click="actions.loadMock" title="测试数据">
          <FlaskConical class="w-4 h-4" />
        </button>
        <button 
          v-if="!isConnected" 
          class="btn btn-sm btn-primary gap-1" 
          @click="actions.connect"
        >
          <Link class="w-4 h-4" />
          连接客户端
        </button>
      </div>
    </div>

    <!-- 主内容 -->
    <main class="flex-1 flex flex-col min-h-0">
      <!-- 错误提示 -->
      <div v-if="errorMessage" class="alert alert-error mb-3">
        <AlertCircle class="w-5 h-5" />
        <span>{{ errorMessage }}</span>
      </div>

      <!-- 加载状态 -->
      <div v-else-if="loading" class="flex-1 flex flex-col items-center justify-center gap-4">
        <Loader2 class="w-10 h-10 text-primary animate-spin" />
        <p class="text-base-content/70">正在获取对局信息...</p>
      </div>

      <!-- 对局面板 -->
      <div v-else-if="gameInfo" class="flex-1 bg-base-200 rounded-xl overflow-hidden border border-base-300 min-h-0">
        <MatchDashboard :data="gameInfo" />
      </div>

      <!-- 空状态 -->
      <div v-else class="flex-1 flex flex-col items-center justify-center text-center">
        <Gamepad2 class="w-16 h-16 opacity-30 mb-4" />
        <h2 class="text-xl font-semibold text-base-content/70 mb-2">暂无对局数据</h2>
        <p class="text-base-content/50 mb-6 flex items-center gap-2">
          按 <kbd class="kbd kbd-sm">Alt</kbd> + <kbd class="kbd kbd-sm">Space</kbd> 快速显示/隐藏
        </p>
        <div class="flex gap-3">
          <button class="btn btn-primary gap-2" @click="actions.connect" v-if="!isConnected">
            <Link class="w-4 h-4" />
            连接客户端
          </button>
          <button class="btn btn-outline gap-2" @click="actions.loadMock">
            <FlaskConical class="w-4 h-4" />
            加载测试数据
          </button>
        </div>
      </div>
    </main>
  </div>
</template>
