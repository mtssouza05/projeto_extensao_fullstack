<template>
  <v-container class="py-10">
    <v-row justify="center">
      <v-col cols="12" md="10" lg="8">
        <v-card class="pa-8" elevation="4" rounded="xl">
          <div class="text-center mb-8">
            <h1 class="text-h4 mb-2 font-weight-bold text-primary">
              🌤️ Previsão do Tempo
            </h1>
            <p class="text-subtitle-1 text-grey-darken-1">
              Confira a previsão horária da cidade selecionada.
            </p>
          </div>
          
         
          <v-row justify="center" class="mb-8">
            <v-col cols="12" sm="8" md="6">
              <v-select
                v-model="selectedCityId"
                :items="cities"
                item-title="name"
                item-value="id"
                label="Selecione a cidade"
                :loading="loadingCities"
                variant="outlined"
                density="comfortable"
              />
              <v-btn
                color="primary"
                @click="fetchForecast"
                :disabled="!selectedCityId"
                size="large"
                block
                elevation="2"
                class="mt-4"
              >
                Buscar Previsão
              </v-btn>
            </v-col>
          </v-row>

          
          <div v-if="forecast.length" class="forecast-container">
            
            <v-card class="mb-6 pa-6 text-center current-weather" elevation="2" rounded="lg">
              <div class="text-body-2 mb-1 current-date">
                {{ formatDate(forecast[0].time) }}
              </div>
              <div class="text-h6 text-grey-darken-1 mb-2">Temperatura Atual</div>
              <div class="text-h2 font-weight-bold temperature-display">
                {{ forecast[0].temperature }}°
              </div>
              <div class="mt-4 d-flex justify-center gap-6">
                <div class="weather-detail">
                  <div class="text-h5">💧</div>
                  <div class="text-caption text-grey">Umidade</div>
                  <div class="text-body-1 font-weight-bold">{{ forecast[0].humidity }}%</div>
                </div>
                <div class="weather-detail">
                  <div class="text-h5">💨</div>
                  <div class="text-caption text-grey">Vento</div>
                  <div class="text-body-1 font-weight-bold">{{ forecast[0].winSpeed }} km/h</div>
                </div>
              </div>
            </v-card>

            
            <v-card class="pa-6 mb-6" elevation="2" rounded="lg">
              <div class="text-h6 mb-4 font-weight-bold">Variação de Temperatura nas Próximas Horas</div>
              
              
              <div class="temp-bars-scroll">
                <div class="temp-bars-container">
                  <div 
                    v-for="(item, index) in forecast" 
                    :key="item.time"
                    class="temp-bar-item"
                    :class="{ 'current': isCurrentHour(item.time) }"
                    @mouseenter="hoveredIndex = index"
                    @mouseleave="hoveredIndex = null"
                  >
                    <div class="temp-value-top">{{ item.temperature }}°</div>
                    <div class="bar-wrapper">
                      <div 
                        class="temp-bar" 
                        :style="getBarStyle(item.temperature)"
                        :class="{ 'hovered': hoveredIndex === index }"
                      ></div>
                    </div>
                    <div class="time-bottom" :class="{ 'current-time': isCurrentHour(item.time) }">
                      {{ formatTime(item.time) }}
                    </div>
                    <div class="date-bottom">{{ formatFullDateTime(item.time).day }}</div>
                    <div v-if="isCurrentHour(item.time)" class="current-badge">Agora</div>
                  </div>
                </div>
              </div>
              
              
              <div class="temp-legend">
                <div class="legend-item">
                  <div class="legend-color hot"></div>
                  <span>Quente (30°+)</span>
                </div>
                <div class="legend-item">
                  <div class="legend-color warm"></div>
                  <span>Agradável (20-30°)</span>
                </div>
                <div class="legend-item">
                  <div class="legend-color cool"></div>
                  <span>Frio (-20°)</span>
                </div>
              </div>
            </v-card>

            <div class="timeline-scroll">
              <div class="timeline-container">
                <div
                  v-for="(item, index) in forecast"
                  :key="item.time"
                  class="timeline-item"
                  :class="{ 'active': index === 0 }"
                >
                  <div class="timeline-card">
                    <div class="date-label">{{ formatFullDateTime(item.time).day }}</div>
                    <div class="time-label">{{ formatFullDateTime(item.time).time }}</div>
                    <div class="temp-icon">
                      <span class="weather-emoji">{{ getWeatherEmoji(item.temperature) }}</span>
                    </div>
                    <div class="temp-value">{{ item.temperature }}°C</div>
                    <div class="weather-info">
                      <span class="info-badge">💧 {{ item.humidity }}%</span>
                      <span class="info-badge">💨 {{ item.winSpeed }}</span>
                    </div>
                  </div>
                </div>
              </div>
            </div>
          </div>
          
          <!-- Mensagem quando não há dados -->
          <div v-else class="text-center text-medium-emphasis mt-6 pa-8">
            <div class="text-h6 mb-2">📍</div>
            Nenhuma previsão carregada. <br>
            Selecione uma cidade e clique em <strong>Buscar Previsão</strong>.
          </div>
        </v-card>
      </v-col>
    </v-row>
  </v-container>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { cityService } from '@/services/cityService'
import { weatherService } from '@/services/weatherService'

const cities = ref<any[]>([])
const selectedCityId = ref<number | null>(null)
const forecast = ref<any[]>([])
const loadingCities = ref(false)
const hoveredIndex = ref<number | null>(null)

function formatTime(timeStr: string) {
  const date = new Date(timeStr)
  return date.toLocaleTimeString('pt-BR', { hour: '2-digit', minute: '2-digit' })
}

function formatDate(timeStr: string) {
  const date = new Date(timeStr)
  return date.toLocaleDateString('pt-BR', { 
    weekday: 'short', 
    day: '2-digit', 
    month: 'short' 
  })
}

function formatFullDateTime(timeStr: string) {
  const date = new Date(timeStr)
  const day = date.toLocaleDateString('pt-BR', { day: '2-digit', month: 'short' })
  const time = date.toLocaleTimeString('pt-BR', { hour: '2-digit', minute: '2-digit' })
  return { day, time }
}

function getWeatherEmoji(temp: number) {
  if (temp >= 30) return '☀️'
  if (temp >= 25) return '🌤️'
  if (temp >= 20) return '⛅'
  if (temp >= 15) return '🌥️'
  return '🌧️'
}

function getBarStyle(temp: number) {
  const temps = forecast.value.map(f => f.temperature)
  const minTemp = Math.min(...temps)
  const maxTemp = Math.max(...temps)
  const range = maxTemp - minTemp || 1
  const heightPercent = ((temp - minTemp) / range) * 60 + 40 
  
  let color = '#3b82f6' 
  if (temp >= 30) color = '#ef4444' 
  else if (temp >= 25) color = '#f59e0b' 
  else if (temp >= 20) color = '#10b981' 
  else if (temp < 15) color = '#6366f1' 
  
  return {
    height: `${heightPercent}%`,
    background: `linear-gradient(180deg, ${color} 0%, ${color}99 100%)`
  }
}

function isCurrentHour(timeStr: string) {
  const forecastDate = new Date(timeStr)
  const now = new Date()
  
  return forecastDate.getDate() === now.getDate() &&
         forecastDate.getMonth() === now.getMonth() &&
         forecastDate.getFullYear() === now.getFullYear() &&
         forecastDate.getHours() === now.getHours()
}

async function fetchForecast() {
  console.log('Buscando previsão para a cidade ID:', selectedCityId.value)
  if (!selectedCityId.value) return
  try {
    const response = await weatherService.getForecast(selectedCityId.value)
    forecast.value = response.data.forecast
  } catch (error) {
    console.error('Erro ao buscar previsão:', error)
  }
}

async function loadCities() {
  loadingCities.value = true
  try {
    const list = await cityService.listCities()
    cities.value = list.data
  } catch (error) {
    console.error('Erro ao carregar cidades:', error)
  } finally {
    loadingCities.value = false
  }
}

onMounted(() => loadCities())
</script>

<style scoped>
.text-primary {
  color: #1e40af !important;
}

.current-weather {
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  color: white;
}

.temperature-display {
  color: white;
  font-size: 4rem !important;
  text-shadow: 2px 2px 4px rgba(0,0,0,0.2);
}

.weather-detail {
  text-align: center;
}

.temperature-chart {
  width: 100%;
}

.temp-bars-scroll {
  overflow-x: auto;
  overflow-y: hidden;
  padding: 1rem 0;
  margin: 0 -1rem;
  padding: 1rem;
}

.temp-bars-scroll::-webkit-scrollbar {
  height: 8px;
}

.temp-bars-scroll::-webkit-scrollbar-track {
  background: #f1f1f1;
  border-radius: 10px;
}

.temp-bars-scroll::-webkit-scrollbar-thumb {
  background: #888;
  border-radius: 10px;
}

.temp-bars-scroll::-webkit-scrollbar-thumb:hover {
  background: #555;
}

.temp-bars-container {
  display: flex;
  gap: 1.5rem;
  padding: 2rem 1rem;
  align-items: flex-end;
  min-height: 250px;
  min-width: min-content;
}

.temp-bar-item {
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 0.5rem;
  cursor: pointer;
  transition: transform 0.2s;
  position: relative;
}

.temp-bar-item:hover {
  transform: scale(1.05);
}

.temp-bar-item.current {
  background: rgba(102, 126, 234, 0.08);
  border-radius: 12px;
  padding: 0.5rem;
  margin: -0.5rem;
}

.temp-value-top {
  font-size: 1.125rem;
  font-weight: bold;
  color: #1e40af;
  min-height: 24px;
}

.bar-wrapper {
  display: flex;
  align-items: flex-end;
  height: 180px;
  width: 50px;
}

.temp-bar {
  width: 100%;
  border-radius: 8px 8px 0 0;
  transition: all 0.3s ease;
  box-shadow: 0 2px 8px rgba(0,0,0,0.1);
}

.temp-bar.hovered {
  box-shadow: 0 4px 16px rgba(0,0,0,0.2);
  transform: scaleY(1.02);
}

.time-bottom {
  font-size: 0.875rem;
  font-weight: 600;
  color: #374151;
  margin-top: 0.5rem;
}

.time-bottom.current-time {
  color: #667eea;
  font-weight: 700;
}

.date-bottom {
  font-size: 0.75rem;
  color: #6b7280;
  text-transform: capitalize;
}

.current-badge {
  position: absolute;
  bottom: -30px;
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  color: white;
  font-size: 0.7rem;
  font-weight: bold;
  padding: 0.25rem 0.75rem;
  border-radius: 12px;
  box-shadow: 0 2px 8px rgba(102, 126, 234, 0.3);
}

.temp-legend {
  display: flex;
  justify-content: center;
  gap: 2rem;
  margin-top: 2rem;
  padding-top: 1.5rem;
  border-top: 1px solid #e5e7eb;
  flex-wrap: wrap;
}

.legend-item {
  display: flex;
  align-items: center;
  gap: 0.5rem;
  font-size: 0.875rem;
  color: #6b7280;
}

.legend-color {
  width: 24px;
  height: 24px;
  border-radius: 4px;
}

.legend-color.hot {
  background: linear-gradient(180deg, #ef4444 0%, #ef444499 100%);
}

.legend-color.warm {
  background: linear-gradient(180deg, #10b981 0%, #10b98199 100%);
}

.legend-color.cool {
  background: linear-gradient(180deg, #6366f1 0%, #6366f199 100%);
}

.timeline-scroll {
  overflow-x: auto;
  padding-bottom: 1rem;
}

.timeline-container {
  display: flex;
  gap: 1rem;
  min-width: min-content;
  padding: 1rem 0;
}

.timeline-item {
  flex-shrink: 0;
  width: 140px;
}

.timeline-item.active .timeline-card {
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  color: white;
  transform: scale(1.05);
  box-shadow: 0 8px 24px rgba(102, 126, 234, 0.4);
}

.timeline-card {
  background: white;
  border: 2px solid #e0e0e0;
  border-radius: 16px;
  padding: 1.5rem 1rem;
  text-align: center;
  transition: all 0.3s ease;
  cursor: pointer;
}

.timeline-card:hover {
  transform: translateY(-4px);
  box-shadow: 0 8px 16px rgba(0,0,0,0.1);
}

.time-label {
  font-size: 0.875rem;
  font-weight: 600;
  margin-bottom: 0.5rem;
  opacity: 0.8;
}

.temp-icon {
  font-size: 2.5rem;
  margin: 0.5rem 0;
}

.weather-emoji {
  display: inline-block;
  animation: float 3s ease-in-out infinite;
}

@keyframes float {
  0%, 100% { transform: translateY(0px); }
  50% { transform: translateY(-10px); }
}

.temp-value {
  font-size: 1.5rem;
  font-weight: bold;
  margin: 0.5rem 0;
}

.weather-info {
  display: flex;
  flex-direction: column;
  gap: 0.25rem;
  margin-top: 0.75rem;
}

.info-badge {
  font-size: 0.75rem;
  opacity: 0.9;
  background: rgba(0,0,0,0.05);
  padding: 0.25rem 0.5rem;
  border-radius: 12px;
}

.timeline-item.active .info-badge {
  background: rgba(255,255,255,0.2);
}

.gap-6 {
  gap: 2rem;
}
</style>