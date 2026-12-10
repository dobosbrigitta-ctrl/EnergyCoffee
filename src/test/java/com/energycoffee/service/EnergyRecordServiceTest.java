
package com.energycoffee.service;

import com.energycoffee.model.EnergyRecord;
import com.energycoffee.model.Site;
import com.energycoffee.repository.EnergyRecordRepository;
import org.junit.jupiter.api.Test;
import org.junit.jupiter.api.extension.ExtendWith;
import org.mockito.InjectMocks;
import org.mockito.Mock;
import org.mockito.ArgumentCaptor;
import org.mockito.junit.jupiter.MockitoExtension;

import static org.junit.jupiter.api.Assertions.*;
import static org.mockito.Mockito.*;

@ExtendWith(MockitoExtension.class)
class EnergyRecordServiceTest {

    @Mock
    private EnergyRecordRepository repository;

    @Mock
    private SiteService siteService;

    @InjectMocks
    private EnergyRecordService energyRecordService;

    @Test
    void saveConsumption_shouldSaveEnergyRecord() {

        Long siteId = 1L;
        Double consumption = 125.5;

        Site site = new Site();

        when(siteService.getSiteById(siteId))
                .thenReturn(site);

        when(repository.save(any(EnergyRecord.class)))
                .thenAnswer(invocation -> invocation.getArgument(0));

        EnergyRecord result =
                energyRecordService.saveConsumption(consumption, siteId);

        assertNotNull(result);
        assertEquals(consumption, result.getConsumption());
        assertSame(site, result.getSite());
        assertNotNull(result.getRecordedAt());

        verify(siteService).getSiteById(siteId);
        verify(repository).save(any(EnergyRecord.class));
    }

    @Test
    void saveConsumption_shouldSaveCorrectRecord() {

        Long siteId = 1L;
        Double consumption = 200.0;

        Site site = new Site();

        when(siteService.getSiteById(siteId))
                .thenReturn(site);

        ArgumentCaptor<EnergyRecord> captor =
                ArgumentCaptor.forClass(EnergyRecord.class);

        when(repository.save(any(EnergyRecord.class)))
                .thenAnswer(invocation -> invocation.getArgument(0));

        energyRecordService.saveConsumption(consumption, siteId);

        verify(repository).save(captor.capture());

        EnergyRecord savedRecord = captor.getValue();

        assertEquals(consumption, savedRecord.getConsumption());
        assertSame(site, savedRecord.getSite());
        assertNotNull(savedRecord.getRecordedAt());
    }
}
