<script setup lang="ts">
import { Construction, BarChart3 } from 'lucide-vue-next'
</script>

<template>
  <div class="h-full bg-gradient-to-br from-slate-50 to-slate-100 p-8">
    <div class="max-w-2xl mx-auto">
      <!-- 页面标题 -->
      <div class="mb-8">
        <h1 class="text-2xl font-bold text-slate-800 flex items-center gap-2">
          <BarChart3 class="w-6 h-6 text-slate-600" />
          战绩统计
        </h1>
        <p class="text-slate-600 mt-1">查看您的历史战绩和数据分析</p>
      </div>
      
      <!-- 开发中卡片 -->
      <div class="bg-white rounded-2xl shadow-lg border border-slate-200 p-12">
        <div class="flex flex-col items-center justify-center text-center">
          <div class="w-20 h-20 rounded-2xl bg-amber-100 flex items-center justify-center mb-6">
            <Construction class="w-10 h-10 text-amber-600" />
          </div>
          <h2 class="text-2xl font-bold text-slate-800 mb-2">功能开发中</h2>
          <p class="text-slate-500 max-w-sm">此功能正在积极开发中，我们将在未来版本中添加完整的战绩统计和数据分析功能，敬请期待！</p>
        </div>
      </div>
    </div>
  </div>
</template>
