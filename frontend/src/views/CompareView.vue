<template>
  <v-container class="compare-container py-12">
    <v-row justify="center">
      <v-col cols="12" md="10" lg="8">
        <!-- Cabeçalho -->
        <div class="header text-center mb-8">
          <h1 class="text-h4 font-weight-bold mb-2">🌤️ Comparar Cidades</h1>
          <p class="text-subtitle-1 text-medium-emphasis">
            Compare o clima entre duas cidades em tempo real
          </p>
        </div>

        <!-- Seletor de cidades -->
        <v-card class="pa-6 mb-6 glass-card">
          <v-row>
            <v-col cols="12" sm="6">
              <v-select
                v-model="city1"
                :items="cities"
                item-title="name"
                item-value="id"
                label="Selecione a primeira cidade"
                variant="outlined"
                density="comfortable"
                prepend-inner-icon="mdi-city"
              />
            </v-col>

            <v-col cols="12" sm="6">
              <v-select
                v-model="city2"
                :items="cities"
                item-title="name"
                item-value="id"
                label="Selecione a segunda cidade"
                variant="outlined"
                density="comfortable"
                prepend-inner-icon="mdi-city-variant"
              />
            </v-col>
          </v-row>

          <div class="text-center mt-4">
            <v-btn
              color="primary"
              size="large"
              class="px-10"
              elevation="2"
              rounded="xl"
              :loading="loading"
              :disabled="!city1 || !city2"
              @click="compareCities"
            >
              Comparar
            </v-btn>
          </div>
        </v-card>

        <!-- Resultado resumo -->
        <v-slide-y-transition>
          <v-card
            v-if="comparison"
            class="pa-5 mb-8 gradient-card"
            elevation="4"
            rounded="xl"
          >
            <v-card-title class="text-h6 font-weight-bold mb-2 text-center">
              🌎 Resultado da comparação
            </v-card-title>
            <v-card-text class="text-center text-body-1">
              <p>🌡️ <strong>Mais quente:</strong> {{ comparison.hottest }}</p>
              <p>💧 <strong>Mais úmida:</strong> {{ comparison.mostHumid }}</p>
              <p>💨 <strong>Ventando mais:</strong> {{ comparison.windiest }}</p>
            </v-card-text>
          </v-card>
        </v-slide-y-transition>

        <!-- Cards das cidades -->
        <v-row v-if="details.city1 && details.city2" class="fade-in">
          <v-col cols="12" md="6">
            <v-card class="city-card pa-6" :class="highlightClass('city1')">
              <h3 class="text-h6 font-weight-bold mb-4 text-center">
                {{ details.city1.name }}
              </h3>
              <div class="metric" :class="metricClass('temperature', 'city1')">
                🌡️ <strong>{{ details.city1.weather.temperature }} °C</strong>
              </div>
              <div class="metric" :class="metricClass('humidity', 'city1')">
                💧 <strong>{{ details.city1.weather.humidity }}%</strong>
              </div>
              <div class="metric" :class="metricClass('wind', 'city1')">
                💨 <strong>{{ details.city1.weather.windSpeed }} km/h</strong>
              </div>
            </v-card>
          </v-col>

          <v-col cols="12" md="6">
            <v-card class="city-card pa-6" :class="highlightClass('city2')">
              <h3 class="text-h6 font-weight-bold mb-4 text-center">
                {{ details.city2.name }}
              </h3>
              <div class="metric" :class="metricClass('temperature', 'city2')">
                🌡️ <strong>{{ details.city2.weather.temperature }} °C</strong>
              </div>
              <div class="metric" :class="metricClass('humidity', 'city2')">
                💧 <strong>{{ details.city2.weather.humidity }}%</strong>
              </div>
              <div class="metric" :class="metricClass('wind', 'city2')">
                💨 <strong>{{ details.city2.weather.windSpeed }} km/h</strong>
              </div>
            </v-card>
          </v-col>
        </v-row>
      </v-col>
    </v-row>
  </v-container>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { cityService } from '@/services/cityService'
import { weatherService } from '@/services/weatherService'

const cities = ref<any[]>([])
const city1 = ref<number | null>(null)
const city2 = ref<number | null>(null)
const comparison = ref<any>(null)
const details = ref<any>({ city1: null, city2: null })
const loading = ref(false)

onMounted(async () => {
  const response = await cityService.listCities()
  cities.value = response.data || []
})

const compareCities = async () => {
  if (!city1.value || !city2.value) return
  loading.value = true
  try {
    const result = await weatherService.compareCities(city1.value, city2.value)
    comparison.value = result.data

    const city1Data = await weatherService.getWeatherByCity(city1.value)
    const city2Data = await weatherService.getWeatherByCity(city2.value)

    details.value = {
      city1: {
        name: cities.value.find(c => c.id === city1.value)?.name,
        weather: city1Data.data,
      },
      city2: {
        name: cities.value.find(c => c.id === city2.value)?.name,
        weather: city2Data.data,
      },
    }
  } catch (err) {
    console.error('Erro ao comparar cidades', err)
  } finally {
    loading.value = false
  }
}

const highlightClass = (which: 'city1' | 'city2') => {
  if (!comparison.value) return ''
  const wins =
    comparison.value.hottest === details.value[which].name ||
    comparison.value.mostHumid === details.value[which].name ||
    comparison.value.windiest === details.value[which].name
  return wins ? 'winner' : ''
}

const metricClass = (metric: string, which: 'city1' | 'city2') => {
  if (!comparison.value) return ''
  const map: Record<string, string> = {
    temperature: 'hottest',
    humidity: 'mostHumid',
    wind: 'windiest',
  }
  return comparison.value[map[metric]] === details.value[which].name
    ? 'metric-highlight'
    : ''
}
</script>

<style scoped>
/* 🌤️ Fundo moderno com gradiente */
/*.compare-container {
  background: linear-gradient(135deg, #e3f2fd 0%, #f5f7fa 100%);
  min-height: 100vh;
} */

/* Cartão translúcido */
.glass-card {
  backdrop-filter: blur(8px);
  background: rgba(255, 255, 255, 0.75);
  border-radius: 16px;
  box-shadow: 0 8px 20px rgba(0, 0, 0, 0.05);
}

/* Card do resultado com leve gradiente */
.gradient-card {
  background: linear-gradient(145deg, #2196f3 0%, #64b5f6 100%);
  color: white;
}

/* Cards das cidades */
.city-card {
  border-radius: 16px;
  background: white;
  box-shadow: 0 6px 16px rgba(0, 0, 0, 0.08);
  transition: transform 0.2s ease, box-shadow 0.2s ease;
}
.city-card:hover {
  transform: translateY(-4px);
  box-shadow: 0 10px 24px rgba(0, 0, 0, 0.12);
}

/* Destaque da cidade vencedora */
.winner {
  border: 2px solid #42a5f5;
  box-shadow: 0 0 20px rgba(33, 150, 243, 0.2);
}

/* Destaque nas métricas vencedoras */
.metric {
  font-size: 1.1rem;
  margin-bottom: 8px;
  padding: 6px 10px;
  border-radius: 8px;
  transition: background-color 0.3s;
}

.metric-highlight {
  background: rgba(33, 150, 243, 0.15);
  font-weight: bold;
}

/* Animação sutil */
.fade-in {
  animation: fadeIn 0.6s ease forwards;
}
@keyframes fadeIn {
  from { opacity: 0; transform: translateY(12px); }
  to { opacity: 1; transform: translateY(0); }
}
</style>
