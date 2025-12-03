<template>
  <v-container class="py-10">
    <v-row justify="center">
      <v-col cols="12" md="10" lg="8">
        <v-card class="pa-8 text-center" elevation="4" rounded="xl">
          <h1 class="text-h4 mb-2 font-weight-bold text-primary">
            📚 Informações Climáticas Gerais 
          </h1>
          <p class="text-subtitle-1 mb-8 text-grey-darken-1">
            Acompanhe a temperatura, umidade e vento das principais cidades.
          </p>

          <v-btn
            color="primary"
            variant="elevated"
            size="large"
            @click="loadCities"
            :loading="loading"
            class="mb-10"
          >
            Atualizar Dados
          </v-btn>

          <v-row v-if="cities.length" dense>
            <v-col
              v-for="city in cities"
              :key="city.id"
              cols="12"
              sm="6"
              md="4"
            >
              <v-card
                class="pa-5 card-glass hover-scale transition-all"
                elevation="3"
                rounded="xl"
              >
                <v-card-title class="text-h6 mb-1 text-primary font-weight-bold">
                  {{ city.name }}
                </v-card-title>
                <v-card-subtitle
                  class="text-h5 font-weight-bold mb-4 text-indigo-darken-2"
                >
                  {{ city.weather?.temperature ?? '--' }} °C
                </v-card-subtitle>

                <v-divider class="my-3"></v-divider>

                <v-card-text class="text-body-2 text-grey-darken-2">
                  <div class="mb-2">💧 <strong>Umidade:</strong> {{ city.weather?.humidity ?? '--' }}%</div>
                  <div>💨 <strong>Vento:</strong> {{ city.weather?.windSpeed ?? '--' }} km/h</div>
                </v-card-text>
              </v-card>
            </v-col>
          </v-row>

          <div v-else class="text-center text-medium-emphasis mt-6">
            Nenhuma cidade carregada ainda. Clique em <strong>Atualizar Dados</strong> para começar.
          </div>
        </v-card>
      </v-col>
    </v-row>
  </v-container>
</template>

<script setup lang="ts">
import { ref } from 'vue'
import { cityService } from '@/services/cityService'
import { weatherService } from '@/services/weatherService'

const cities = ref<any[]>([])
const loading = ref(false)

const loadCities = async () => {
  loading.value = true
  try {
    const list = await cityService.listCities()
    console.log('Cidades carregadas:', list)

    for (const city of list.data) {
      let cityData = await weatherService.getWeatherByCity(city.id)
      city.weather = cityData.data
      console.log(`Dados climáticos para:`, city.weather)
    }

    cities.value = list.data
  } catch (error) {
    console.error('Erro ao carregar dados:', error)
  } finally {
    loading.value = false
  }
}
</script>

<style scoped>
.card-glass {
  background: rgba(255, 255, 255, 0.9);
  border: 1px solid rgba(230, 230, 230, 0.7);
  backdrop-filter: blur(10px);
  box-shadow: 0 6px 16px rgba(0, 0, 0, 0.08);
}

.hover-scale:hover {
  transform: translateY(-4px) scale(1.03);
}

.transition-all {
  transition: all 0.25s ease-in-out;
}

.text-primary {
  color: #1e40af !important;
}
</style>
