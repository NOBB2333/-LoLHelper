<script setup lang="ts">
import { ref, onMounted, watch } from 'vue'
import { backend, type AppSettings, type ChampionInfo } from '@/rpc'
import { Gamepad2, User, Ban, FolderOpen, Check, Settings } from 'lucide-vue-next'

// 设置状态
const settings = ref<AppSettings>({
  autoAcceptMatch: false,
  autoAcceptDelay: 0,
  autoPickChampionId: 0,
  autoBanChampionId: 0,
  lolClientPath: ''
})

// 英雄列表
const champions = ref<ChampionInfo[]>([])
const loadingChampions = ref(false)

// 保存状态
const saving = ref(false)
const saveSuccess = ref(false)

// 加载设置
const loadSettings = async () => {
  try {
    const data = await backend.getSettings()
    settings.value = data
  } catch (e) {
    console.error('Failed to load settings:', e)
  }
}

// 加载英雄列表
const loadChampions = async () => {
  loadingChampions.value = true
  try {
    const data = await backend.getChampions()
    champions.value = [{ id: 0, name: '不自动选择', alias: '' }, ...data]
  } catch (e) {
    console.error('Failed to load champions:', e)
  } finally {
    loadingChampions.value = false
  }
}

// 保存设置
const saveSettings = async () => {
  saving.value = true
  saveSuccess.value = false
  
  try {
    const success = await backend.saveSettings(settings.value)
    if (success) {
      saveSuccess.value = true
      setTimeout(() => { saveSuccess.value = false }, 2000)
    }
  } catch (e) {
    console.error('Failed to save settings:', e)
  } finally {
    saving.value = false
  }
}

// 自动保存
watch(settings, () => {
  saveSettings()
}, { deep: true })

onMounted(async () => {
  await loadSettings()
  await loadChampions()
})
</script>

<template>
  <div class="h-full bg-gradient-to-br from-slate-50 to-slate-100 p-8 overflow-y-auto">
    <div class="max-w-2xl mx-auto space-y-6">
      <!-- 页面标题 -->
      <div class="flex items-center justify-between">
        <div>
          <h1 class="text-2xl font-bold text-slate-800 flex items-center gap-2">
            <Settings class="w-6 h-6 text-slate-600" />
            设置
          </h1>
          <p class="text-slate-600 mt-1">自定义您的应用偏好</p>
        </div>
        <div 
          v-if="saveSuccess" 
          class="flex items-center gap-1 px-3 py-1.5 bg-green-100 text-green-700 rounded-lg text-sm font-medium"
        >
          <Check class="w-4 h-4" />
          已保存
        </div>
      </div>
      
      <!-- 自动接受对局 -->
      <div class="bg-white rounded-2xl shadow-lg border border-slate-200 overflow-hidden">
        <div class="p-6">
          <h3 class="text-lg font-bold text-slate-800 flex items-center gap-2 mb-4">
            <div class="w-8 h-8 rounded-lg bg-blue-100 flex items-center justify-center">
              <Gamepad2 class="w-5 h-5 text-blue-600" />
            </div>
            自动接受对局
          </h3>
          
          <div class="space-y-4">
            <label class="flex items-center justify-between cursor-pointer">
              <div>
                <span class="font-medium text-slate-800">启用自动接受</span>
                <p class="text-sm text-slate-500">匹配成功后自动接受对局</p>
              </div>
              <input type="checkbox" class="toggle toggle-primary" v-model="settings.autoAcceptMatch" />
            </label>
            
            <div v-if="settings.autoAcceptMatch" class="pt-2 border-t border-slate-100">
              <label class="flex items-center justify-between">
                <div>
                  <span class="font-medium text-slate-800">延迟时间</span>
                  <p class="text-sm text-slate-500">接受前等待 <strong class="text-blue-600">{{ settings.autoAcceptDelay }}</strong> 秒</p>
                </div>
                <input 
                  type="range" 
                  v-model.number="settings.autoAcceptDelay" 
                  min="0" 
                  max="10" 
                  class="range range-primary range-sm w-40"
                />
              </label>
            </div>
          </div>
        </div>
      </div>

      <!-- 自动选择英雄 -->
      <div class="bg-white rounded-2xl shadow-lg border border-slate-200 overflow-hidden">
        <div class="p-6">
          <h3 class="text-lg font-bold text-slate-800 flex items-center gap-2 mb-4">
            <div class="w-8 h-8 rounded-lg bg-cyan-100 flex items-center justify-center">
              <User class="w-5 h-5 text-cyan-600" />
            </div>
            自动选择英雄
          </h3>
          
          <label class="flex items-center justify-between">
            <div>
              <span class="font-medium text-slate-800">自动选择</span>
              <p class="text-sm text-slate-500">选人阶段自动锁定英雄</p>
            </div>
            <select 
              v-model.number="settings.autoPickChampionId" 
              class="px-4 py-2 bg-slate-50 border border-slate-200 rounded-lg text-slate-800 focus:outline-none focus:ring-2 focus:ring-blue-500 min-w-48"
            >
              <option v-for="champ in champions" :key="champ.id" :value="champ.id">
                {{ champ.name }}
              </option>
            </select>
          </label>
        </div>
      </div>

      <!-- 自动禁用英雄 -->
      <div class="bg-white rounded-2xl shadow-lg border border-slate-200 overflow-hidden">
        <div class="p-6">
          <h3 class="text-lg font-bold text-slate-800 flex items-center gap-2 mb-4">
            <div class="w-8 h-8 rounded-lg bg-red-100 flex items-center justify-center">
              <Ban class="w-5 h-5 text-red-500" />
            </div>
            自动禁用英雄
          </h3>
          
          <label class="flex items-center justify-between">
            <div>
              <span class="font-medium text-slate-800">自动禁用</span>
              <p class="text-sm text-slate-500">禁用阶段自动禁用英雄</p>
            </div>
            <select 
              v-model.number="settings.autoBanChampionId" 
              class="px-4 py-2 bg-slate-50 border border-slate-200 rounded-lg text-slate-800 focus:outline-none focus:ring-2 focus:ring-blue-500 min-w-48"
            >
              <option v-for="champ in champions" :key="champ.id" :value="champ.id">
                {{ champ.name }}
              </option>
            </select>
          </label>
        </div>
      </div>

      <!-- 客户端路径 -->
      <div class="bg-white rounded-2xl shadow-lg border border-slate-200 overflow-hidden">
        <div class="p-6">
          <h3 class="text-lg font-bold text-slate-800 flex items-center gap-2 mb-4">
            <div class="w-8 h-8 rounded-lg bg-amber-100 flex items-center justify-center">
              <FolderOpen class="w-5 h-5 text-amber-600" />
            </div>
            客户端路径
          </h3>
          
          <input 
            type="text" 
            v-model="settings.lolClientPath" 
            placeholder="自动检测或手动输入"
            class="w-full px-4 py-3 bg-slate-50 border border-slate-200 rounded-lg text-slate-800 placeholder-slate-400 focus:outline-none focus:ring-2 focus:ring-blue-500"
          />
        </div>
      </div>
    </div>
  </div>
</template>
