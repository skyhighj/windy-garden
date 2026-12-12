package com.windy_garden.common.config;

import org.springframework.beans.factory.annotation.Value;
import org.springframework.context.annotation.Configuration;
import org.springframework.web.servlet.config.annotation.CorsRegistry;
import org.springframework.web.servlet.config.annotation.WebMvcConfigurer;

@Configuration
public class WebConfig implements WebMvcConfigurer{
	
	@Value("${app.fronted.url}")
	private String frontendUrl;
	
	@Override
	public void addCorsMappings(CorsRegistry registry) {
		registry.addMapping("/**")
				.allowedOrigins(frontendUrl)
				.allowedMethods("GET", "POST", "PATCH", "DELETE", "PUT", "OPTIONS")
				.allowCredentials(true);
	}
}
